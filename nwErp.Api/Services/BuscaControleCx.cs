using Dapper;
using Hangfire;
using Hangfire.Console;
using Hangfire.Server;
using Microsoft.Data.SqlClient;
using nwErp.Api.Configuration;
using nwErp.Api.Persistencia;

namespace nwErp.Api.Services;

public class BuscaControleCx
{
    private readonly IConfiguration _configuration;
    private readonly IPersistencia _persistencia;
    private readonly ILogger<BuscaControleCx> _logger;
    private readonly string connectionTerrazzo;
    private readonly string connectionWinthor;

    public BuscaControleCx(IConfiguration configuration, IPersistencia persistencia, ILogger<BuscaControleCx> logger)
    {
        _configuration = configuration;
        _persistencia = persistencia;
        _logger = logger;
        connectionTerrazzo = _configuration.GetConnectionString("SqlServerConnection");
        connectionWinthor = _configuration.GetConnectionString("OracleDbConnection");
    }

    private string QueryBuscaControleCx()
    {
        string sql = @"
                SELECT 
                    ID AS ID_CAIXA,
                    DataAbertura AS DATAINICIO,
                    HoraAberturaTxt AS HORAINICIO,
                    DataFechamento AS DATAFIM,
                    HoraFechamentoTxt AS HORAFIM,
                    USUARIOABERTURA AS CODIGOUSUARIO,
                    UPPER(UsuarioNomeAbertura) AS USUARIOCAIXA,
                    CASE 
                        WHEN ISNULL(
                            (SELECT TOP 1 matricula FROM XFUNCIONARIOS WHERE XFUNCIONARIOS.chapa_rm = ControleCaixa.Funcionario), 
                            0
                        ) > 0
                        THEN (SELECT TOP 1 matricula FROM XFUNCIONARIOS WHERE XFUNCIONARIOS.chapa_rm = ControleCaixa.Funcionario)
                        ELSE 3099 
                    END AS MATRICULA,
                    0 AS NUMCAR
                FROM 
                    ControleCaixa 
                WHERE 
                    DataAbertura >= @data AND DataFechamento IS NOT NULL";

        return sql;
    }

    public async Task GetControleCxAsync(IJobCancellationToken cancellationToken)
    {
        // Obtenha o PerformContext via JobContext ou outras formas, se necessário
        // var context = JobContext.GetCurrentPerformContext();

        try
        {
            using (var sqlConnection = new SqlConnection(connectionTerrazzo))
            {
                await sqlConnection.OpenAsync(cancellationToken.ShutdownToken);
                var data = await sqlConnection.QueryAsync<DTI_TERRAZZO_CONTROLECX>(
                    QueryBuscaControleCx(),
                    new { data = DateTime.Now.AddDays(-1) });

                if (data != null && data.Any())
                {
                    foreach (var it in data)
                    {
                        var lista = _persistencia.CarregarLista(new PCFECHAMENTOMOVCX(),
                            (PCFECHAMENTOMOVCX pcmovcx) => pcmovcx.Numfechamentomovcx == it.ID_CAIXA);

                        PCFECHAMENTOMOVCX _pcmovcx = lista?.FirstOrDefault() ?? new PCFECHAMENTOMOVCX();

                        if (_pcmovcx != null && _pcmovcx.Numfechamentomovcx == it.ID_CAIXA)
                        {
                            // A instância já existe, não é necessário continuar
                            if (_pcmovcx.Dtfechamento == null && it.DATAFIM != null)
                            {
                                _pcmovcx.Dtfechamento = it.DATAFIM;
                                _persistencia.Persistir(TipoPersistencia.ALTERAR, _pcmovcx);
                            }

                            continue;
                        }

                        decimal numeroCarregamento = 0;

                        _pcmovcx.Codfilial = "2";
                        _pcmovcx.Codfunccx = it.MATRICULA;
                        _pcmovcx.Numcaixa = 300;
                        _pcmovcx.Numfechamentomovcx = it.ID_CAIXA;
                        _pcmovcx.Nummovimentopdv = numeroCarregamento;
                        _pcmovcx.Dtmovimentocx = it.DATAINICIO;
                        _pcmovcx.Dtabertura = it.DATAINICIO;
                        _pcmovcx.Dtfechamento = it.DATAFIM;
                        _pcmovcx.Exportado = "S";
                        _pcmovcx.Horaabertura = Convert.ToDecimal(it.HORAINICIO.Substring(0, 2));
                        _pcmovcx.Minutoabertura = 0;
                        _pcmovcx.Horafechamento = Convert.ToDecimal(it.HORAFIM.Substring(0, 2));
                        _persistencia.Persistir(TipoPersistencia.INCLUIR, _pcmovcx);
                        _pcmovcx = null; // Resetar a instância após o uso
                    }
                }
                else
                {
                    _logger.LogInformation("Nenhum dado encontrado na consulta SQL.");
                }
            }
        }
        catch (SqlException ex)
        {
            _logger.LogError(ex, $"Erro SqlException: {ex.Number} - {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao executar GetControleCxAsync.");
            cancellationToken.ThrowIfCancellationRequested();
        }
    }
}