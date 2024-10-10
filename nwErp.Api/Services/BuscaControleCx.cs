using Dapper;
using Hangfire.Console;
using Hangfire.Server;
using Microsoft.Data.SqlClient;
using nwErp.Api.Configuration;
using nwErp.Api.Persistencia;

namespace nwErp.Api.Services;

public class BuscaControleCx
{
    private PerformContext _context;
    private CancellationToken _cancellationToken;
    private readonly IConfiguration _configuration;
    private readonly string connectionTerrazzo;
    private readonly string connectionWinthor;
    private IPersistencia _persistencia;
    
    public BuscaControleCx(PerformContext context, CancellationToken cancellationToken,IConfiguration configuration, IPersistencia persistencia)
    {
        _context = context;
        _configuration = configuration;
        _cancellationToken = cancellationToken;
        _persistencia = persistencia;
        connectionTerrazzo = _configuration.GetConnectionString("SqlServerConnection");
        connectionWinthor = _configuration.GetConnectionString("OracleDbConnection");
    }
    private string QueryBuscaControleCx()
    {
        string sql =  @" SELECT ID ID_CAIXA,
        DataAbertura DATAINICIO,
        HoraAberturaTxt HORAINICIO,
        DataFechamento DATAFIM,
        HoraFechamentoTxt HORAFIM,
        USUARIOABERTURA CODIGOUSUARIO,
        UPPER(UsuarioNomeAbertura)USUARIOCAIXA,
        CASE WHEN
            ISNULL((SELECT TOP 1 matricula FROM XFUNCIONARIOS WHERE XFUNCIONARIOS.chapa_rm = ControleCaixa.Funcionario), 0 ) > 0
            THEN (SELECT TOP 1 matricula FROM XFUNCIONARIOS WHERE XFUNCIONARIOS.chapa_rm = ControleCaixa.Funcionario)
            ELSE 3099 END AS MATRICULA,
            0 NUMCAR
        FROM ControleCaixa WHERE DataAbertura >=  @data AND DataFechamento IS NOT NULL";
       
        return sql;
    }
    
      public async Task GetControleCxAsync(PerformContext context, CancellationToken cancellationToken)
        {
            try
            {
                using (var sqlConnection = new SqlConnection(connectionTerrazzo))
                {
                    await sqlConnection.OpenAsync(cancellationToken);
                    var data = await sqlConnection.QueryAsync<DTI_TERRAZZO_CONTROLECX>(QueryBuscaControleCx(), new { data = DateTime.Now.AddDays(-1) });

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
                        context.WriteLine("Nenhum dado encontrado na consulta SQL.");
                    }

                }
            }
            catch (SqlException ex)
            {
                context.WriteLine($"Erro SqlException: {ex.Number} - {ex.Message}");
                UtilidadeLogConsole.LogConsole($"Erro SqlException: {ex.Number} - {ex.Message}",
                    nameof(GetControleCxAsync), UtilidadeLogConsole.TipoMensagem.Erro);
                context.WriteLine(ex.ToString());
                throw;
            }
                
            catch (Exception ex)
            {
                UtilidadeLogConsole.LogConsole($"ConnectionString:{connectionTerrazzo}",
                    nameof(GetControleCxAsync), UtilidadeLogConsole.TipoMensagem.Atencao);
                UtilidadeLogConsole.LogConsole($"Falha: {ex.StackTrace} - {ex.Message}",
                    nameof(GetControleCxAsync), UtilidadeLogConsole.TipoMensagem.Erro);
                cancellationToken.ThrowIfCancellationRequested();
            }
        }
}