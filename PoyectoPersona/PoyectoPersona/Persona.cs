using System;
namespace AgendaPersona
{
	public class Persona
	{
		public string nombre;
		public int telefono;
		public string email;


		//Contructor por defecto
		public Persona()
		{
			this.nombre = "ejemplo";
			this.telefono = 2;
			this.email = "as@as.com";
		}

		//Contructor po parametro
		public Persona(string nombreRecibido, int telefonoRecibido, string emailRecibido)
		{
			this.nombre = nombreRecibido;
			this.telefono = telefonoRecibido;
			this.email = emailRecibido;
		}

		public String getNombre()
		{
			return nombre;
		}

		public void setNombre(string nombre)
		{
			this.nombre = nombre;
		}

		public int getTelefono()
		{
			return telefono;
		}

		public void setTelefono(int telefono)
		{
			this.telefono = telefono;
        }
		public String getEmail()
		{
			return email;	
		}
		public void setEmail(string email)
		{
			this.email = email;	
        }

    }
}
