using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace AgendaGTK //
{
    public class SQLiteDataBase : Database
    {
        private SqliteConnection connection; //
        private string DatabaseName;

        public SQLiteDataBase(string DatabaseName)
        {
            this.DatabaseName = DatabaseName;
            string  filePath = @"./" + DatabaseName;

            if(File.Exists(filePath))
            {
                Connect();
                CloseConnect();
            }
            else
            {
                CreateDataBase();
                CloseConnect();
            }
        }

        private void CreateDataBase()
        {
            string  filePath = @"./DBAgenda.sql";

            Connect();

            if(File.Exists(filePath))
            {
                string sqlScript = File.ReadAllText(filePath);
                try
                {

                using var cmd = new SqliteCommand(sqlScript, connection);
                
                cmd.CommandText = sqlScript;
                cmd.ExecuteNonQuery();

                }
                catch (SqliteException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("No es posible leer el archivo de script");
            }
            CloseConnect();
        }

        public void Connect()
        {
            try
            {
                string dataSource = @"Data Source=./" + DatabaseName;
                connection = new SqliteConnection(dataSource);
                connection.Open();
            }
            catch(SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(ArgumentException exa)
            {
                Console.WriteLine(exa.Message);
            }
        }

        public void CloseConnect()
        {
            if(connection != null)
            {
                connection.Close();
            }
        }

        public void InsertarContacto(Contacto contacto) //Actualizacion
        {
            Connect();
            try
            {
                string query = "INSERT INTO Contactos (nombre, apellidos, telefono, direccion, localidad, email, fecha) VALUES (@nombre, @apellidos, @telefono, @direccion, @localidad, @email, @fecha);";
                using var cmd = new SqliteCommand(query, connection);
                
                cmd.Parameters.AddWithValue("@nombre", contacto.Nombre); //contacto es un objeto
                cmd.Parameters.AddWithValue("@apellidos", contacto.Apellidos); 
                cmd.Parameters.AddWithValue("@telefono", contacto.Telefono);
                cmd.Parameters.AddWithValue("@direccion", contacto.Direccion);
                cmd.Parameters.AddWithValue("@localidad", contacto.Localidad);
                cmd.Parameters.AddWithValue("@email", contacto.Email);
                cmd.Parameters.AddWithValue("@fecha", contacto.Fecha);

                cmd.Prepare();
                cmd.ExecuteNonQuery();
            }

            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            CloseConnect();
        }

        public List<Contacto> GetAllContactos()
        {
            //Vector para datos
            List<Contacto> listaContactos = new List<Contacto>();

            Connect();
            try
            {
                string query = "SELECT * From Contactos";

                using var cmd = new SqliteCommand(query, connection);
                SqliteDataReader sdr = cmd.ExecuteReader();

                while(sdr.Read())
                {
                //Console.WriteLine($"{rdr.GetInt32(0)} {DateOnly.FromDateTime(DateTime.ParseExact(rdr.GetString(1), "dd/MM/yyyy", null))} {rdr.GetString(2)} {rdr.GetString(3)} {rdr.GetString(4)} {rdr.GetString(5)} {rdr.GetString(6)} {rdr.GetString(7)}");

                    Contacto contacto = new Contacto();
                    contacto.Id_contacto = sdr.GetInt32(0);
                    contacto.Nombre = sdr.GetString(1);
                    contacto.Apellidos = sdr.GetString(2);
                    contacto.Telefono = sdr.GetString(3);
                    contacto.Direccion = sdr.GetString(4);
                    contacto.Localidad = sdr.GetString(5);
                    contacto.Email = sdr.GetString(6);
                    if(sdr.GetString(7) != String.Empty)
                    {
                        //Console.WriteLine("vacio");
                        contacto.Fecha = DateOnly.FromDateTime(DateTime.ParseExact(sdr.GetString(7), "dd-MM-yyyyy",null));
                    }
                    listaContactos.Add(contacto);
                }
            }
             catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            catch (FormatException exf)
            {
                Console.WriteLine(exf.Message);
            }

            CloseConnect();
            return listaContactos; //regresar lista
        }
        public Contacto GetContacto(int id)
        {
            //Objeto Contacto
            Contacto contacto = null;

            Connect();

            try
            {
                string query = "SELECT * FROM Contactos  WHERE id = " + id + ";";

                using var cmd = new SqliteCommand(query, connection);
                SqliteDataReader sdr = cmd.ExecuteReader();

                cmd.ExecuteNonQuery();

                if (sdr.Read())
                {
                    contacto = new Contacto();
                    contacto.Id_contacto = sdr.GetInt32(0);
                    contacto.Nombre = sdr.GetString(1);
                    contacto.Apellidos = sdr.GetString(2);
                    contacto.Telefono = sdr.GetString(3);
                    contacto.Direccion = sdr.GetString(4);
                    contacto.Localidad = sdr.GetString(5);
                    contacto.Email = sdr.GetString(6);
                    contacto.Fecha = DateOnly.FromDateTime(DateTime.ParseExact(sdr.GetString(7), "dd-MM-yyyyy", null));
          /*       if(sdr.GetString(7) != String.Empty)
                    {
                        contacto.Fecha = DateOnly.FromDateTime(DateTime.ParseExact(sdr.GetString(7), "dd-MM-yyyyy",null));
                    }
                    else
                    {
                        contacto.Fecha = DateOnly.FromDateTime(DateTime.ParseExact("00-00-0000", "dd-MM-yyyyy", null));
                    } */
                }
            } 
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            catch (FormatException exf)
            {
                Console.WriteLine(exf.Message);
            }
            CloseConnect();

            return contacto; //regresar lista 
        }
        public void UpdateContacto(Contacto contacto)
        {
             Connect();
            try
            {
                //query.CommandText = "UPDATE Contactos SET(fecha, tipo, nombre, apellido, direccion, telefono, email) VALUES(@fecha, @tipo, @nombre, @apellido, @direccion, @telefono, @email) WHERE id=" + contacto.Id + ";";
                string query = "UPDATE Contactos SET nombre = @nombre, apellidos = @apellidos, telefono = @telefono, direccion = @direccion, localidad = @localidad, email = @email, fecha = @fecha WHERE id_contactos = @id;";
                using var comd = new SqliteCommand(query, connection);

                comd.Parameters.AddWithValue("@id", contacto.Id_contacto); //contacto es un objeto
                comd.Parameters.AddWithValue("@nombre", contacto.Nombre); //contacto es un objeto
                comd.Parameters.AddWithValue("@apellidos", contacto.Apellidos);
                comd.Parameters.AddWithValue("@telefono", contacto.Telefono);
                comd.Parameters.AddWithValue("@direccion", contacto.Direccion);
                comd.Parameters.AddWithValue("@localidad", contacto.Localidad);
                comd.Parameters.AddWithValue("@email", contacto.Email);
                comd.Parameters.AddWithValue("@fecha", contacto.Fecha.ToString());

                comd.Prepare();

                //comd.ExecuteNonQuery();

                var rowInserted = comd.ExecuteNonQuery();
                //Console.WriteLine(rowInserted + " row update");
                //Console.WriteLine("row inserted");
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            CloseConnect();       
        }

            public void DeleteContacto(int id)
        {
            Connect();
            try
            {
                string query = "DELETE FROM Contactos WHERE id_contactos = @id;";

                using var cmd = new SqliteCommand(query, connection);
                
                cmd.Parameters.AddWithValue("@id", id); //contacto es un objeto
                cmd.Prepare();

                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            CloseConnect();       
        }

         public List<Contacto> SearchFirstOrLastName(string name) //buscar por nombre y apellidos
        {
        //Vector para datos
         List<Contacto> listaContactos = new List<Contacto>();

            Connect();
            try
            {
                //string query = "SELECT * From Contactos WHERE nombre LIKE '%@name%' OR apellidos LIKE '%@name%';";
                //string query = "SELECT * From Contactos WHERE (nombre LIKE @name OR apellidos LIKE @name);";
                string query = "SELECT * From Contactos WHERE (nombre LIKE '%" + name + "%' OR apellidos LIKE '%" + name + "%');";

                using var cmd = new SqliteCommand(query, connection);
                SqliteDataReader sdr = cmd.ExecuteReader();
                //cmd.Parameters.AddWithValue("@name", name); 

                while(sdr.Read())
                {
                    Contacto contacto = new Contacto();
                    contacto.Id_contacto = sdr.GetInt32(0);
                    contacto.Nombre = sdr.GetString(1);
                    contacto.Apellidos = sdr.GetString(2);
                    contacto.Telefono = sdr.GetString(3);
                    contacto.Direccion = sdr.GetString(4);
                    contacto.Localidad = sdr.GetString(5);
                    contacto.Email = sdr.GetString(6);
                    if(sdr.GetString(7) != String.Empty)
                    {
                        contacto.Fecha = DateOnly.FromDateTime(DateTime.ParseExact(sdr.GetString(7), "dd-MM-yyyyy",null));
                    }
                    listaContactos.Add(contacto);
                }
            }
             catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException exa)
            {
                Console.WriteLine(exa.Message);
            }
            catch (FormatException exf)
            {
                Console.WriteLine(exf.Message);
            }
            CloseConnect();
            
            return listaContactos; //regresar lista
        }
    }
}