using BankSphere.Entity;
using BankSphere.Exceptions;
using BankSphere.Util;
using Microsoft.Data.SqlClient;
using System;

namespace BankSphere.Dao
{
    public class CustomerDaoSql : ICustomerDao
    {
        private readonly SqlConnection conn = DBConnection.GetConnection();

        public Customer RegisterCustomer(Customer customer)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string checkSql = "SELECT COUNT(*) FROM Customer WHERE Email = @Email OR NationalID = @NID";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn, sqlTxn))
                {
                    checkCmd.Parameters.AddWithValue("@Email", customer.Email);
                    checkCmd.Parameters.AddWithValue("@NID", customer.NationalID);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                        throw new DuplicateCustomerException("Customer with same Email or NationalID already exists.");
                }

                string sql = @"INSERT INTO Customer (FirstName, LastName, Email, NationalID)
                               OUTPUT INSERTED.CustomerID
                               VALUES (@FirstName, @LastName, @Email, @NID)";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@NID", customer.NationalID);

                customer.CustomerID = (int)cmd.ExecuteScalar();
                sqlTxn.Commit();
                return customer;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public Customer GetCustomerById(int customerId)
        {
            string sql = "SELECT * FROM Customer WHERE CustomerID = @Id";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", customerId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Customer(
                    (int)reader["CustomerID"],
                    reader["FirstName"].ToString()!,
                    reader["LastName"].ToString()!,
                    reader["Email"].ToString()!,
                    reader["NationalID"].ToString()!
                );
            }
            throw new Exception($"Customer #{customerId} not found.");
        }

        public Customer GetCustomerByNationalId(string nationalId)
        {
            string sql = "SELECT * FROM Customer WHERE NationalID = @NID";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@NID", nationalId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Customer(
                    (int)reader["CustomerID"],
                    reader["FirstName"].ToString()!,
                    reader["LastName"].ToString()!,
                    reader["Email"].ToString()!,
                    reader["NationalID"].ToString()!
                );
            }
            throw new Exception($"Customer with NationalID {nationalId} not found.");
        }

        public bool UpdateCustomer(Customer customer)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string sql = "UPDATE Customer SET FirstName = @FirstName, LastName = @LastName, Email = @Email WHERE CustomerID = @Id";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@Id", customer.CustomerID);
                bool updated = cmd.ExecuteNonQuery() > 0;
                sqlTxn.Commit();
                return updated;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }

        public bool DeleteCustomer(int customerId)
        {
            using SqlTransaction sqlTxn = conn.BeginTransaction();
            try
            {
                string sql = "DELETE FROM Customer WHERE CustomerID = @Id";
                using SqlCommand cmd = new SqlCommand(sql, conn, sqlTxn);
                cmd.Parameters.AddWithValue("@Id", customerId);
                bool deleted = cmd.ExecuteNonQuery() > 0;
                sqlTxn.Commit();
                return deleted;
            }
            catch
            {
                sqlTxn.Rollback();
                throw;
            }
        }
    }
}