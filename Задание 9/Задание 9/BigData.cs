using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_9
{
    public class BigData : IDisposable
    {
        private byte[] data;
        private bool disposed = false;

        public BigData(int size)
        {
            data = new byte[size];
            Console.WriteLine("Большой массив создан.");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Тут освобождаются управляемые ресурсы
                    data = null;
                }

                // Тут освобождались бы неуправляемые ресурсы

                Console.WriteLine("Ресурсы освобождены.");
                disposed = true;
            }
        }

        ~BigData()
        {
            Dispose(false);
        }
    }
}
