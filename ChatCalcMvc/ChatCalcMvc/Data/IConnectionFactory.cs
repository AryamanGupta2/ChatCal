using System.Data;

namespace ChatCalcMvc.Data;

public interface IConnectionFactory
{
    IDbConnection Create();
}
