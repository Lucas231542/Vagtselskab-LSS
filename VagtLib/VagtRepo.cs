using System;
using System.Collections.Generic;
using System.Text;
using VagtLib;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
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
            using (DbConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = @"INSERT INTO Vagter
        (Dato, StartTid, SlutTid, Adresse,
        KundensOpgaveBeskrivelse, Virksomhed, LSSBeskrivelse, Krav,
        AntalMedarbejder)
        VALUES
        (@Dato, @StartTid, @SlutTid, @Adresse,
        @KundensOpgaveBeskrivelse, @Virksomhed, @LSSBeskrivelse, @Krav,
        @AntalMedarbejder);

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (DbCommand cmd = conn.LavKommando(sql))
                {
                    cmd.Parameters.AddWithValue("@Dato", vagt.Dato);
                    cmd.Parameters.AddWithValue("@StartTid", vagt.StartTid);
                    cmd.Parameters.AddWithValue("@SlutTid", vagt.SlutTid);
                    cmd.Parameters.AddWithValue("@Adresse", vagt.Adresse);
                    cmd.Parameters.AddWithValue("@KundensOpgaveBeskrivelse", vagt.KundensOpgaveBeskrivelse);
                    cmd.Parameters.AddWithValue("@Virksomhed", vagt.Virksomhed);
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
            using (DbConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Vagter WHERE VagtId = @VagtId";

                using (DbCommand cmd = new SqlCommand(sql, (SqlConnection)conn))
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
                    using (DbDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Vagt vagt = new Vagt
                            {
                                VagtId = reader.GetInt32(0),
                                Dato = reader.GetDateTime(1),
                                StartTid = reader.GetDateTime(2),
                                SlutTid = reader.GetDateTime(3),
                                Adresse = reader.GetString(4),
                                KundensOpgaveBeskrivelse = reader.GetString(5),
                                Virksomhed = reader.GetString(6),
                                LSSBeskrivelse = reader.GetString(7),
                                Krav = reader.GetString(8),
                                AntalMedarbejder = reader.GetInt32(9)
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
            using (DbConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE Vagter SET
                Virksomhed = @Virksomhed,
                Dato = @Dato,
                StartTid = @StartTid,
                SlutTid = @SlutTid,
                Adresse = @Adresse,
                KundensOpgaveBeskrivelse = @KundensOpgaveBeskrivelse,
                LSSBeskrivelse = @LSSBeskrivelse,
                Krav = @Krav,
                AntalMedarbejder = @AntalMedarbejder
                WHERE VagtId = @VagtId";

                using (DbCommand cmd = conn.LavKommando(sql))
                {
                    cmd.Parameters.AddWithValue("@VagtId", vagt.VagtId);
                    cmd.Parameters.AddWithValue("@Dato", vagt.Dato);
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
            using (DbConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Vagter WHERE VagtId = @VagtId";

                using (DbCommand cmd = conn.LavKommando(sql))
                {
                    cmd.Parameters.AddWithValue("@VagtId", id); 
                    cmd.ExecuteNonQuery(); 
                }
            }
        }
        
        // Tilføjet af Sofyane Amrhar: US10 (vagter pr. virksomhed)
        public Dictionary<string, int> GetAntalVagterPrVirksomhed(DateTime fra, DateTime til)
        {
            Dictionary<string, int> antal = new Dictionary<string, int>();

            using (DbConnection conn = _dbConnecter.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Virksomhed, COUNT(*) FROM Vagter WHERE Dato >= @fra AND Dato < @til GROUP BY Virksomhed ORDER BY Virksomhed";
                using (DbCommand cmd = conn.LavKommando(sql))
                {
                    cmd.Parameters.AddWithValue("@fra", fra);
                    cmd.Parameters.AddWithValue("@til", til);

                    using (DbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            antal.Add(reader.GetString(0), reader.GetInt32(1));
                        }
                    }
                }
            }

            return antal;
        }
    }
}

