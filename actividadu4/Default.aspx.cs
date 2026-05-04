using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class _Default : Page
    {
        actividadu4Entities db = new actividadu4Entities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarAlumnos();
            }
        }
        void CargarAlumnos()
        {
            var lista = db.alumnos.ToList();
            gvAlumnos.DataSource = lista;
            gvAlumnos.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                alumnos alu = new alumnos();
                alu.numero_control = txtControl.Text;
                alu.nombre = txtNombre.Text;
                alu.apellidos = txtApellidos.Text;

                if (!string.IsNullOrEmpty(txtEdad.Text))
                    alu.edad = int.Parse(txtEdad.Text);

                alu.telefono = txtTelefono.Text;
                alu.correo = txtCorreo.Text;
                alu.domicilio = txtDomicilio.Text;

           
                alu.fecha_registro = DateTime.Parse(txtFecha.Text);

                db.alumnos.Add(alu);
                db.SaveChanges();

                CargarAlumnos();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvAlumnos.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvAlumnos.SelectedDataKey.Value);
                    var mat = db.alumnos.FirstOrDefault(d => d.id_alumno == id);

                    if (mat != null)
                    {
                        mat.nombre = txtNombre.Text;
                        mat.apellidos = txtApellidos.Text;
                        mat.edad = int.Parse(txtEdad.Text);
                        mat.telefono = txtTelefono.Text;
                        mat.correo = txtCorreo.Text;
                        mat.domicilio = txtDomicilio.Text;
                        mat.fecha_registro = DateTime.Parse(txtFecha.Text);

                        db.SaveChanges();
                        CargarAlumnos();
                    }
                }
            
            }
            catch (Exception ex) {  }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            var consulta = from a in db.alumnos
                           select a;

            if (!string.IsNullOrEmpty(txtNombre.Text))
            {
                string busqueda = txtNombre.Text;
                consulta = consulta.Where(a => a.nombre.Contains(busqueda) || a.apellidos.Contains(busqueda));
            }

            var listaOrdenada = consulta.OrderBy(a => a.apellidos).ThenBy(a => a.nombre).ToList();
            gvAlumnos.DataSource = listaOrdenada;
            gvAlumnos.DataBind();
        }

        protected void gvAlumnos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvAlumnos.SelectedIndex >= 0)
            {
                int id = Convert.ToInt32(gvAlumnos.SelectedDataKey.Value);
                var mat = db.alumnos.FirstOrDefault(d => d.id_alumno == id);
                if (mat != null)
                {
                    txtControl.Text = mat.numero_control;
                    txtNombre.Text = mat.nombre;
                    txtApellidos.Text = mat.apellidos;
                    txtEdad.Text = mat.edad.HasValue ? mat.edad.Value.ToString() : string.Empty;
                    txtTelefono.Text = mat.telefono;
                    txtCorreo.Text = mat.correo;
                    txtDomicilio.Text = mat.domicilio;
                    txtFecha.Text = mat.fecha_registro.HasValue ? mat.fecha_registro.Value.ToString("yyyy-MM-dd") : string.Empty;
                }
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvAlumnos.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvAlumnos.SelectedDataKey.Value);
                    var mat = db.alumnos.FirstOrDefault(d => d.id_alumno == id);
                    if (mat != null)
                    {
                        db.alumnos.Remove(mat);
                        db.SaveChanges();
                        CargarAlumnos();
                      
                        txtControl.Text = string.Empty;
                        txtNombre.Text = string.Empty;
                        txtApellidos.Text = string.Empty;
                        txtEdad.Text = string.Empty;
                        txtTelefono.Text = string.Empty;
                        txtCorreo.Text = string.Empty;
                        txtDomicilio.Text = string.Empty;
                        txtFecha.Text = string.Empty;
                        
                        gvAlumnos.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }


        }


    }
}