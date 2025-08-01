using System.Collections.Generic;

namespace Benner.CadastroApp.Services
{
    public interface IStorageService
    {
        List<T> Load<T>(string fileName);
        void Save<T>(string fileName, List<T> data);
    }

}
