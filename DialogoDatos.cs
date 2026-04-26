using System;
using AgendaGTK;
using Gtk;
using UI = Gtk.Builder.ObjectAttribute;

namespace GtkNamespace
{
    class DialogoDatos : Dialog
    {
        [UI] private Button btnAceptar = null;   
        [UI] private Button btnCancelar = null;  //
        [UI] private Entry txtNombre = null;    
        [UI] private Entry txtApellido = null;    
        [UI] private Entry txtTelefono = null;    
        [UI] private Entry txtDireccion = null;    
        [UI] private Entry txtLocalidad = null;    
        [UI] private Entry txtEmail = null;    
        [UI] private Entry txtFecha = null;    
        public Contacto contacto { get; set; } //permite almacenar el contacto creado o editado en el dialogo
        private int id = 0;
        public DialogoDatos() : this(new Builder("DialogoDatos.glade")) { }
        public DialogoDatos(Contacto contacto) : this(new Builder("DialogoDatos.glade"))
        {
            this.id = contacto.Id_contacto;
            this.txtNombre.Text = contacto.Nombre;
            this.txtApellido.Text = contacto.Apellidos;
            this.txtTelefono.Text = contacto.Telefono;
            this.txtDireccion.Text = contacto.Direccion;
            this.txtLocalidad.Text = contacto.Localidad;
            this.txtEmail.Text = contacto.Email;
            this.txtFecha.Text = contacto.Fecha.ToString();
        }
        private DialogoDatos(Builder builder) : base(builder.GetRawOwnedObject("DialogoDatos"))
        {
            builder.Autoconnect(this);
            //this.Title = "Agregar / Editar";
            DefaultResponse = ResponseType.Cancel;

            Response += Dialog_Response;

             btnAceptar.Clicked += OnbtnAceptar_Clicked;
        }

        private void OnbtnAceptar_Clicked(object sender, EventArgs e)
        {
            contacto = new Contacto();
            
            contacto.Id_contacto = this.id; //permite mantener el mismo id en caso de editar un contacto existente

            contacto.Nombre = this.txtNombre.Text;
            contacto.Apellidos = this.txtApellido.Text;
            contacto.Telefono = this.txtTelefono.Text;
            contacto.Direccion = this.txtDireccion.Text;    
            contacto.Localidad = this.txtLocalidad.Text;
            contacto.Email = this.txtEmail.Text;

            string fecha = txtFecha.Text;

            string[] numFecha = fecha.Split('/');

            contacto.Fecha = new DateOnly(Convert.ToInt32(numFecha[2]), Convert.ToInt32(numFecha[1]), Convert.ToInt32(numFecha[0])); 

            Hide();
        }

        private void Dialog_Response(object o, ResponseArgs args)
        {
            Hide();
        }
    }
}
