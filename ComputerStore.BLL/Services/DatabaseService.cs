
using ComputerStore.DAL.Database;

namespace ComputerStore.BLL.Services
{
    public class DatabaseService
    {
        public bool KiemTraKetNoi(out string message)
        {
            return DbConnection.KiemTraKetNoi(out message);
        }
    }
}
