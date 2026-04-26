using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace AgendaGTK
{
    public interface Database
    {
        void Connect();
        void InsertarContacto(Contacto contacto);
        List<Contacto> GetAllContactos();
        List<Contacto> SearchFirstOrLastName(string name);
        Contacto GetContacto(int id);
        void UpdateContacto(Contacto contacto);
        void DeleteContacto(int id);
        void  CloseConnect();
    }
}

