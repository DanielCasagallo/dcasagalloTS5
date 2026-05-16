using dcasagalloS5.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace dcasagalloS5.Repositories
{
    public class PersonRepository
    {
        string _dbpath; //Ruta
        private SQLiteConnection _conn;
        public string Status { get; set; }

        private void Init()
        {
            if (_conn is not null)
            return;
            _conn = new(_dbpath);
            _conn.CreateTable<Persona>();

        }

        public PersonRepository(string dbPath) 
        {  
            _dbpath = dbPath;
        }

        // Metodo CREATE Person (Crear)
        public void AddPerson(string name)
        {
            int result = 0;
            try
            {
                Init();
                if (string.IsNullOrEmpty(name))
                    throw new Exception("El Nombre es requerido");

                Persona person = new() { Name = name };
                result = _conn.Insert(person);
                Status = string.Format("Dato Ingresado", result, name);
                
                }
                    catch (Exception ex)
                {
                    Status = string.Format("Error: " + ex.Message);
            }
        }

        // Método READ Person (Leer/Listar)
        public List<Persona> GetAllPerson()
        {
            try
            {
                Init();
                return _conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {

                Status = string.Format("Error", ex.Message);
            }

            return new List<Persona>();
        }

        // Método ACTUALIZAR
        public void UpdatePerson(Persona person)
        {
            try
            {
                Init();

                if (person == null)
                    throw new Exception("Seleccione una persona");

                _conn.Update(person);

                Status = $"Persona actualizada: {person.Name}";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
        }

        // ELIMINAR
        public void DeletePerson(Persona person)
        {
            try
            {
                Init();

                if (person == null)
                    throw new Exception("Persona vacía");

                _conn.Delete(person);

                Status = $"Persona eliminada: {person.Name}";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
        }
    }
}
