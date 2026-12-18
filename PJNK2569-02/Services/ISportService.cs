using System;
using System.Collections.Generic;
using System.Text;

namespace PJNK2569_02.Services
{
    public interface ISportService
    {
        void Generate();
        void Display();
        void Create();
        void Edit();
        void Delete();

        void GenerateTransactions();
        void DisplayTransaction();

        void SportReport();
        void TransactionReport();
    }
}
