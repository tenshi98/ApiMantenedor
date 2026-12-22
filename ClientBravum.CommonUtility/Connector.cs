using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClientBravum.CommonUtility
{
    public class Connector
    {
        private string conn = string.Empty;
        public Connector(string conn)
        {
            this.conn = conn;
        }


        private SqlConnection CadenaConexionSql => new SqlConnection(strcnn);
        public string strcnn
        {
            get
            {
                string strcon = ConfigurationManager.AppSettings["strconn"];
                var str = strcon;
                try
                {
                    if (!string.IsNullOrEmpty(str))
                    {
                        return str;
                    }
                }
                catch (ArgumentNullException)
                {
                    return string.Empty;
                }
                catch (ArgumentException)
                {
                    return string.Empty;
                }
                return string.Empty;
            }
        }
        public string DataConexionNonQuery(string Query)
        {
            string resultado = string.Empty;
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.Text;

                        command.Connection = conn;
                        command.Connection.Open();
                        resultado = command.ExecuteScalar().ToString();

                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                }


            }
            catch (InvalidCastException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (ObjectDisposedException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (ArgumentException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (InvalidOperationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (SqlException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (System.IO.IOException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (FormatException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (System.Configuration.ConfigurationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }

            if (fcatch)
            {
            }

            return string.IsNullOrEmpty(resultado) ? string.Empty : resultado;
        }

        public string DataConexionNonQuery(string Query, List<SqlParameter> Parameters)
        {
            string resultado = string.Empty;
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                ValidateSp(ref Query);
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        foreach (SqlParameter elemento in Parameters)
                        { command.Parameters.Add(elemento); }

                        command.Connection = conn;
                        command.Connection.Open();
                        resultado = command.ExecuteScalar().ToString();

                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                }


            }
            catch (InvalidCastException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (ObjectDisposedException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (ArgumentException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (InvalidOperationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (SqlException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (System.IO.IOException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (FormatException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }
            catch (System.Configuration.ConfigurationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
            }

            if (fcatch)
            {
            }

            return string.IsNullOrEmpty(resultado) ? string.Empty : resultado;
        }

        public DataTable DataInformation(string Query, List<SqlParameter> Parameters)
        {
            DataTable dt = new DataTable();
            string resultado = string.Empty;
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                ValidateSp(ref Query);
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        foreach (SqlParameter elemento in Parameters)
                        { command.Parameters.Add(elemento); }

                        command.Connection = conn;
                        command.Connection.Open();

                        SqlDataAdapter sda = new SqlDataAdapter(command);
                        sda.Fill(dt);

                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                    return dt;
                }
            }
            catch (InvalidCastException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (ObjectDisposedException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (ArgumentException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (InvalidOperationException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (SqlException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (System.IO.IOException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (FormatException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (ConfigurationException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }

            return dt;
        }

        public async Task<DataTable> DataInformationAsync(string procedimiento, List<SqlParameter> parametros)
        {
            var dt = new DataTable();
            var resultado = string.Empty;
            var catcherror = string.Empty;
            var fcatch = false;
            try
            {
                ValidateSp(ref procedimiento);
                using (SqlConnection db = CadenaConexionSql)
                {
                    using (SqlCommand cmd = db.CreateCommand())
                    {
                        cmd.Connection = db;
                        cmd.CommandText = procedimiento;
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (!Equals(parametros, null))
                            parametros.ForEach(parametro => cmd.Parameters.Add(parametro));

                        if (db.State != ConnectionState.Open) await db.OpenAsync();

                        using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                        {
                            await Task.Run(() => adaptador.Fill(dt));
                            db.Close();
                        }
                        cmd.Parameters.Clear();
                        cmd.Dispose();
                    }
                }
            }
            catch (InvalidCastException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (ObjectDisposedException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (ArgumentException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (InvalidOperationException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (SqlException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (System.IO.IOException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (FormatException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            catch (System.Configuration.ConfigurationException e) { ManejarExcepcion(ref catcherror, ref fcatch, e); }
            return dt;
        }

        private static void ManejarExcepcion(ref string catcherror, ref bool fcatch, Exception e)
        {
            catcherror = e.Message.ToString() ?? e.InnerException.ToString();
            fcatch = true;
            throw new Exception(e.Message);
        }

        public DataSet DataConexion(string Query)
        {
            DataSet dataset = new DataSet();
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                ValidateSp(ref Query);
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.Text;

                        command.Connection = conn;
                        command.Connection.Open();

                        using (SqlDataAdapter dataadapter = new SqlDataAdapter(command))
                        {
                            dataadapter.Fill(dataset);
                            dataadapter.Dispose();
                        }
                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                }



                return dataset;
            }
            catch (InvalidCastException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ObjectDisposedException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ArgumentException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (InvalidOperationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (SqlException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.IO.IOException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (FormatException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.Configuration.ConfigurationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }

            if (fcatch)
            {
            }
        }
        public DataSet DataConexion(string Query, List<SqlParameter> Parameters)
        {
            DataSet dataset = new DataSet();
            DataTable dt = new DataTable();
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                ValidateSp(ref Query);
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        foreach (SqlParameter elemento in Parameters)
                        { command.Parameters.Add(elemento); }

                        command.Connection = conn;
                        command.Connection.Open();

                        using (SqlDataAdapter dataadapter = new SqlDataAdapter(command))
                        {
                            dataadapter.Fill(dataset);
                            dataadapter.Dispose();
                        }
                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                }



                return dataset;
            }
            catch (InvalidCastException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ObjectDisposedException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ArgumentException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (InvalidOperationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (SqlException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.IO.IOException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (FormatException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.Configuration.ConfigurationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }

            if (fcatch)
            {
            }
        }
        public DataTable DataInformation(string Query)
        {
            DataTable dt = new DataTable();
            string resultado = string.Empty;
            string catcherror = string.Empty;
            bool fcatch = false;

            try
            {
                ValidateSp(ref Query);
                using (SqlConnection conn = CadenaConexionSql)
                {
                    using (SqlCommand command = new SqlCommand(Query))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Connection = conn;
                        command.Connection.Open();

                        SqlDataAdapter sda = new SqlDataAdapter(command);
                        sda.Fill(dt);

                        command.Parameters.Clear();
                        command.Dispose();
                    }
                    conn.Dispose();
                }

                return dt;

                try { } catch (Exception) { }
            }
            catch (InvalidCastException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ObjectDisposedException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (ArgumentException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (InvalidOperationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (SqlException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.IO.IOException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (FormatException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }
            catch (System.Configuration.ConfigurationException e)
            {
                catcherror = e.Message.ToString() ?? e.InnerException.ToString();
                fcatch = true;
                throw new Exception(e.Message);
            }

            if (fcatch)
            {
            }
        }

        private static void ValidateSp(ref string strString)
        {
            if (string.IsNullOrEmpty(strString)) return;

            strString = Regex.Replace(strString, "WHERE", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "--", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, ";--", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "\\/\\*", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "\\*\\/", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "||", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "@@", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "SELECT \\* FROM", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "SELECT", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "DELETE ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "' or '", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "' = '", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "EXECUTE ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "FETCH ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "INSERT ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "KILL SESSION", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "SELECT \\*", "", RegexOptions.IgnoreCase);
            // strString = Regex.Replace(strString, "SYS", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, " SYSOBJECTS", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, " SYSCOLUMNS", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, " TABLE ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "UPDATE ", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "\\/>", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "<\\/", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, "<", "", RegexOptions.IgnoreCase);
            strString = Regex.Replace(strString, ">", "", RegexOptions.IgnoreCase);
        }
    }
}
