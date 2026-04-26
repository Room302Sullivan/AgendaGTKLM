using System;
using System.Collections.Generic;
using Gtk;
using GtkNamespace;
using UI = Gtk.Builder.ObjectAttribute;

namespace AgendaGTK
{
    class MainWindow : Window
    {
        [UI] private TreeView trvContactos = null;
        [UI] private Entry txtNombre = null;
        [UI] private Button btnBuscar = null;
        [UI] private Button btnAgregar = null;
        [UI] private Button btnVerEditar = null;
        [UI] private Button btnEliminar = null;
   
        private SQLiteDataBase dbSqlite = new SQLiteDataBase("./agenda.db");
        private ListStore store;
        enum Column
        {
            Id,
            ApellidoNombre,
            Direccion,
            Telefono,
            Email
        }
        private List<Contacto> contactos;
        private int idSelected; //permite almacenar el id del contacto seleccionado en el TreeView
        public MainWindow() : this(new Builder("MainWindow.glade")) { }

        private MainWindow(Builder builder) : base(builder.GetRawOwnedObject("MainWindow"))
        {
            builder.Autoconnect(this);

            DeleteEvent += Window_DeleteEvent;
            
            store = CreateModel();

            contactos = dbSqlite.GetAllContactos();

            foreach(Contacto contacto in contactos)
            {
                store.AppendValues(contacto.Id_contacto, contacto.Apellidos + " , " + contacto.Nombre, 
                contacto.Direccion,  contacto.Telefono, contacto.Email);
            }

            trvContactos.Model = store; 
        
            AddColumns(trvContactos);

            trvContactos.EnableGridLines = TreeViewGridLines.Both;

            trvContactos.RowActivated += OnRowActivate;

            trvContactos.Selection.Changed += OnSelectedChange;

            btnBuscar.Clicked += BtnBuscar_Clicked;
            btnAgregar.Clicked += BtnAgregar_Clicked;
            btnVerEditar.Clicked += BtnVerEditar_Clicked;
            btnEliminar.Clicked += BtnEliminar_Clicked;

            ShowAll();
        }
        private void OnSelectedChange(object sender, EventArgs e) //    
        {
            TreeIter selected;

            if(trvContactos.Selection.GetSelected(out selected))
            {
                idSelected = (int) trvContactos.Model.GetValue(selected, 0); // (int)obtiene el id del contacto seleccionado en el TreeView
            }
        }
        private void OnRowActivate(object sender, RowActivatedArgs args)
        {
            TreeIter iter;

            TreeView view = (TreeView) sender;

            if (view.Model.GetIter(out iter, args.Path))
            {
                idSelected = (int) view.Model.GetValue(iter, (int) Column.Id);

                string row = " " + view.Model.GetValue(iter, (int) Column.Id);
                row += ", " + (string) view.Model.GetValue(iter, (int) Column.ApellidoNombre);

                MessageDialog md = new MessageDialog(this, 
                DialogFlags.DestroyWithParent, MessageType.Info,
                ButtonsType.Close, row);
                md.Run();
                md.Destroy();
            }
        }

        private void AddColumns(TreeView trvContactos)
        {
            CellRendererText rendererText = new CellRendererText();
            TreeViewColumn column = new TreeViewColumn("Id",
             rendererText, "text", Column.Id); //renderiza el texto de la columna Id
            column.SortColumnId = (int)Column.Id; //permite ordenar por la columna Id
            trvContactos.AppendColumn(column);
            trvContactos.GetColumn(0).Visible = false; //oculta la columna Id

            rendererText = new CellRendererText();
            column = new TreeViewColumn("Apellido y Nombre", 
            rendererText, "text", Column.ApellidoNombre); //renderiza el texto de la columna Apellido y Nombre
            column.SortColumnId = (int)Column.ApellidoNombre; //permite ordenar por la columna Apellido y Nombre
            column.Resizable = true; //permite redimensionar la columna Apellido y Nombre
            trvContactos.AppendColumn(column);

            rendererText = new CellRendererText();
            column = new TreeViewColumn("Dirección", 
            rendererText, "text", Column.Direccion); //renderiza el texto de la columna Dirección
            column.SortColumnId = (int)Column.Direccion; //permite ordenar por la columna Dirección
            column.Resizable = true; //permite redimensionar la columna Dirección
            trvContactos.AppendColumn(column);

            rendererText = new CellRendererText();
            column = new TreeViewColumn("Teléfono", 
            rendererText, "text", Column.Telefono); //renderiza el texto de la columna Teléfono
            column.SortColumnId = (int)Column.Telefono; //permite ordenar por la columna Teléfono
            column.Resizable = true; //permite redimensionar la columna Teléfono
            trvContactos.AppendColumn(column);

            rendererText = new CellRendererText();
            column = new TreeViewColumn("E-mail", 
            rendererText, "text", Column.Email); //renderiza el texto de la columna Email
            column.SortColumnId = (int)Column.Email; //permite ordenar por la columna Email
            trvContactos.AppendColumn(column);
        }
        private ListStore CreateModel()
        {
            ListStore store = new ListStore(typeof(int), typeof(string),
             typeof(string), typeof(string), typeof(string));

             return store;
        }
        private void BtnEliminar_Clicked(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
            MessageDialog md = new MessageDialog(this, 
            DialogFlags.DestroyWithParent, MessageType.Question,
            ButtonsType.YesNo, "¿Está seguro de eliminar este registro?");
            if ((ResponseType) md.Run() == ResponseType.Yes)
            {
                dbSqlite.DeleteContacto(idSelected); //elimina el contacto seleccionado en el TreeView por su id
            }
            //md.Run();
            actualizarTabla(); //actualiza la tabla para mostrar los cambios realizados
            md.Destroy();
        }
        private void BtnVerEditar_Clicked(object sender, EventArgs e)
        {
            /*
            MessageDialog md = new MessageDialog(this, 
            DialogFlags.DestroyWithParent, MessageType.Info,
             ButtonsType.Close, " " + idSelected);
            md.Run();   
            md.Destroy();
            */
            Contacto contactotmp = dbSqlite.GetContacto(idSelected); //obtiene el contacto seleccionado en el TreeView por su id
            DialogoDatos editarDatos = new DialogoDatos(contactotmp); //crea un nuevo dialogo para editar el contacto seleccionado
            ResponseType resultado = (ResponseType) editarDatos.Run();
            if (resultado == ResponseType.Accept)
            {
                Contacto contacto = editarDatos.contacto; //obtiene el contacto editado en el dialogo

                dbSqlite.UpdateContacto(contacto); //actualiza el contacto en la base de datos

                actualizarTabla(); //actualiza la tabla para mostrar los cambios realizados

                MessageDialog md = new MessageDialog(this,
                 DialogFlags.DestroyWithParent, MessageType.Info,
                ButtonsType.Close,"Contacto actualizado");  
                md.Run();
                md.Destroy(); 
            }else if (resultado == ResponseType.Cancel){
                /*
                MessageDialog md = new MessageDialog(this,
                 DialogFlags.DestroyWithParent, MessageType.Info,
                ButtonsType.Close,"Edición cancelada");  
                md.Run();
                md.Destroy(); */
            }
            editarDatos.Destroy(); //cierra el dialogo de edición
        }
        
        private void BtnAgregar_Clicked(object sender, EventArgs e)
        {
            DialogoDatos agregarDatos = new DialogoDatos();
            //agregarDatos.Run(); //muestra el dialogo para agregar un nuevo contacto
            ResponseType resultado = (ResponseType) agregarDatos.Run();

            if (resultado == ResponseType.Accept) 
            {
                    Contacto contacto = agregarDatos.contacto; //obtiene el contacto creado en el dialogo

                    dbSqlite.InsertarContacto(contacto); //inserta el contacto en la base de datos

                    actualizarTabla();

                    MessageDialog md = new MessageDialog(this,
                     DialogFlags.DestroyWithParent, MessageType.Info,
                    ButtonsType.Close,"Contacto guardado");  
                    md.Run();
                   md.Destroy();
                }else if (resultado == ResponseType.Cancel){
                    /*
                    MessageDialog md = new MessageDialog(this,
                     DialogFlags.DestroyWithParent, MessageType.Info,
                    ButtonsType.Close,"Creación cancelada");  
                    md.Run();
                    md.Destroy(); */
            }
            agregarDatos.Destroy(); //cierra el dialogo de agregar contacto
        
        }

        private void actualizarTabla()
        {
            contactos = null;
            store.Clear(); //limpia el ListStore para mostrar los contactos actualizados
            contactos = dbSqlite.GetAllContactos(); //obtiene todos los contactos de la base de datos

             foreach(Contacto contactos in contactos)
            {
                store.AppendValues(contactos.Id_contacto, contactos.Apellidos + " , " + contactos.Nombre, 
                contactos.Direccion,  contactos.Telefono, contactos.Email);
            }

        }


        private void Window_DeleteEvent(object sender, DeleteEventArgs a)
        {
            Application.Quit();
        }

          private void BtnBuscar_Clicked(object sender, EventArgs e)
        {
            contactos = null; 

            store.Clear(); //limpia el ListStore para mostrar solo el contacto buscado

            string buscar = txtNombre.Text; //obtiene el texto ingresado en el Entry para buscar el contacto

            contactos = dbSqlite.SearchFirstOrLastName(buscar); //obtiene el contacto buscado de la base de datos

            foreach(Contacto contactos in contactos)
            {
                store.AppendValues(contactos.Id_contacto,
                 contactos.Apellidos + " , " + contactos.Nombre, 
                contactos.Direccion, contactos.Telefono, contactos.Email);
            }
        }
    }
}
