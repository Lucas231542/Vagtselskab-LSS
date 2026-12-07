using System;
using System.Collections.Generic;
using System.Text;
using VagtLib;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Razor.Vagtselskab.Repositories
{
    public class VagtRepo : IVagtRepo
    {
        private readonly DBConnecter _dbConnecter;

        public VagtRepo(DBConnecter dbConnecter)
        {
            _dbConnecter = dbConnecter;
        }
        

        // Opret vagt
        public int Add(Vagt vagt)
        {
            using (SqlConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Vagter
        (Virksomhed, StartTid, SlutTid, Adresse,
        KundensOpgaveBeskrivelse, LSSBeskrivelse, Krav,
        AntalMedarbejder)
        VALUES
        (@Virksomhed, @StartTid, @SlutTid, @Adresse,
        @KundensOpgaveBeskrivelse, @LSSBeskrivelse, @Krav,
        @AntalMedarbejder);

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@VagtId", vagt.VagtId);
                    cmd.Parameters.AddWithValue("@Virksomhed", vagt.Virksomhed);
                    cmd.Parameters.AddWithValue("@StartTid", vagt.StartTid);
                    cmd.Parameters.AddWithValue("@SlutTid", vagt.SlutTid);
                    cmd.Parameters.AddWithValue("@Adresse", vagt.Adresse);
                    cmd.Parameters.AddWithValue("@KundensOpgaveBeskrivelse", vagt.KundensOpgaveBeskrivelse);
                    cmd.Parameters.AddWithValue("@LSSBeskrivelse", vagt.LSSBeskrivelse);
                    cmd.Parameters.AddWithValue("@Krav", vagt.Krav);
                    cmd.Parameters.AddWithValue("@AntalMedarbejder", vagt.AntalMedarbejder);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }


        // Find vagt
        public Vagt GetById(int id)
        {
            using (SqlConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Vagter WHERE VagtId = @VagtId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@VagtId", id);

                    //using (SqlDataReader reader = cmd.ExecuteReader())
                    //{
                    //    if (reader.Read())
                    //    {
                    //        Vagt vagt = new Vagt
                    //        {
                    //            VagtId = reader.GetInt32(0),
                    //            StartTid = reader.GetDateTime(2),
                    //            SlutTid = reader.GetDateTime(3),
                    //            Adresse = reader.GetString(4),
                    //            KundensOpgaveBeskrivelse = reader.GetString(5),
                    //            Virksomhed = reader.GetString(6),
                    //            LSSBeskrivelse = reader.GetString(7),
                    //            Krav = reader.GetString(8),
                    //            AntalMedarbejder = reader.GetInt32(9)
                    //        };
                    //        return vagt; 
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Vagt vagt = new Vagt
                            {
                                VagtId = reader.GetInt32(0),
                                StartTid = reader.GetDateTime(1),
                                SlutTid = reader.GetDateTime(2),
                                Adresse = reader.GetString(3),
                                KundensOpgaveBeskrivelse = reader.GetString(4),
                                Virksomhed = reader.GetString(5),
                                LSSBeskrivelse = reader.GetString(6),
                                Krav = reader.GetString(7),
                                AntalMedarbejder = reader.GetInt32(8)
                            };
                            return vagt;



                        }
                        return null;
                    }
                }

            }
        }
        

            
        
        


        // Rediger vagt
        public void Update(Vagt vagt)
        {
            using (SqlConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE Vagter SET
                Virksomhed = @Virksomhed,
                StartTid = @StartTid,
                SlutTid = @SlutTid,
                Adresse = @Adresse,
                KundensOpgaveBeskrivelse = @KundensOpgaveBeskrivelse,
                LSSBeskrivelse = @LSSBeskrivelse,
                Krav = @Krav,
                AntalMedarbejder = @AntalMedarbejder
                WHERE VagtId = @VagtId";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@VagtId", vagt.VagtId);
                    cmd.Parameters.AddWithValue("@Virksomhed", vagt.Virksomhed);
                    cmd.Parameters.AddWithValue("@StartTid", vagt.StartTid);
                    cmd.Parameters.AddWithValue("@SlutTid", vagt.SlutTid);
                    cmd.Parameters.AddWithValue("@Adresse", vagt.Adresse);
                    cmd.Parameters.AddWithValue("@KundensOpgaveBeskrivelse", vagt.KundensOpgaveBeskrivelse);
                    cmd.Parameters.AddWithValue("@LSSBeskrivelse", vagt.LSSBeskrivelse);
                    cmd.Parameters.AddWithValue("@Krav", vagt.Krav);
                    cmd.Parameters.AddWithValue("@AntalMedarbejder", vagt.AntalMedarbejder);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Slet vagt
        public void Delete(int id)
        {
            using (SqlConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Vagter WHERE VagtId = @VagtId";

                using (SqlCommand cmd = new SqlCommand(sql, conn)) 
                {
                    cmd.Parameters.AddWithValue("@VagtId", id); 
                    cmd.ExecuteNonQuery(); 
                }
            }
        }
    }
}

