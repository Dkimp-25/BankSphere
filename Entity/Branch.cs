using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Entity
{
    public class Branch
    {
        private int _branchId;
        private string _branchName = "";
        private string _city = "";

        public Branch() { }

        public Branch(int branchId, string branchName, string city)
        {
            _branchId = branchId;
            _branchName = branchName;
            _city = city;
        }

        public int BranchID { get { return _branchId; } set { _branchId = value; } }
        public string BranchName { get { return _branchName; } set { _branchName = value; } }
        public string City { get { return _city; } set { _city = value; } }

        public override string ToString()
        {
            return $"Branch #{_branchId}: {_branchName} ({_city})";
        }
    }
}