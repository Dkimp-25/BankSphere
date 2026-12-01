using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class Branch
    {
        private int _branchId;
        private string _branchName = string.Empty;
        private string _city = string.Empty;

        public Branch() { }

        public Branch(int branchId, string branchName, string city)
        {
            _branchId = branchId;
            _branchName = branchName;
            _city = city;
        }

        public int BranchID { get => _branchId; set => _branchId = value; }
        public string BranchName { get => _branchName; set => _branchName = value; }
        public string City { get => _city; set => _city = value; }

        public override string ToString() => $"Branch #{_branchId}: {_branchName} ({_city})";
    }
}
