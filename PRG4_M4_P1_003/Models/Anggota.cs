using PRG4_M4_P1_003.Models;
using System;
using System.Data.SqlClient;

namespace PRG4_M4_P1_003.Models
{
    public class Anggota
    {
        private readonly string _connectionString;

        private readonly SqlConnection connection;

        public Anggota(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            connection = new SqlConnection(_connectionString);

        }

        public List<AnggotaModel> getAllData()
        {
            List<AnggotaModel> anggotaList = new List<AnggotaModel>();
            try
            {
                string query = "select * from Anggota";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    AnggotaModel anggota = new AnggotaModel
                    {
                        id = Convert.ToInt32(reader["id"].ToString()),
                        nama = reader["nama"].ToString(),
                        umur = Convert.ToInt32(reader["umur"].ToString()),
                        alamat = reader["alamat"].ToString(),
                        nohp = reader["nohp"].ToString()
                    };
                    anggotaList.Add(anggota);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return anggotaList;
        }


        public AnggotaModel getData(int id)
        {
            AnggotaModel anggotaModel = new AnggotaModel();
            try
            {
                string query = "select * from Anggota where id=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                anggotaModel.id = Convert.ToInt32(reader["id"].ToString());
                anggotaModel.nama = reader["nama"].ToString();
                anggotaModel.umur = Convert.ToInt32(reader["umur"].ToString());
                anggotaModel.alamat = reader["alamat"].ToString();
                anggotaModel.nohp = reader["nohp"].ToString();
                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return anggotaModel;
        }

        public void insertData(AnggotaModel anggotaModel)
        {
            try
            {
                string query = "insert into Anggota values(@p1,@p2,@p3,@p4)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", anggotaModel.nama);
                command.Parameters.AddWithValue("@p2", anggotaModel.umur);
                command.Parameters.AddWithValue("@p3", anggotaModel.alamat);
                command.Parameters.AddWithValue("@p4", anggotaModel.nohp);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public void updateData(AnggotaModel anggotaModel)
        {
            try
            {
                string query = " update Anggota " +
                    " set nama = @p2" +
                    " ,umur = @p3" +
                    " ,alamat = @p4" +
                    " ,nohp = @p5" +
                    " where id = @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", anggotaModel.id);
                command.Parameters.AddWithValue("@p2", anggotaModel.nama);
                command.Parameters.AddWithValue("@p3", anggotaModel.umur);
                command.Parameters.AddWithValue("@p4", anggotaModel.alamat);
                command.Parameters.AddWithValue("@p5", anggotaModel.nohp);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void deleteData(int id)
        {
            try
            {
                string query = "delete from Anggota where id= @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }



    }
}
