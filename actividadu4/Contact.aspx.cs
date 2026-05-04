using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class Contact : Page
    {
        actividadu4Entities db = new actividadu4Entities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarDocentes();
            }
        }

        protected void CargarDocentes()
        {
            var lista = db.docentes.OrderBy(d => d.apellidos).ToList();
            gvDocentes.DataSource = lista;
            gvDocentes.DataBind();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreBusqueda = txtNombre.Text.Trim();
                string apellidoBusqueda = txtApellidos.Text.Trim();
                var listaFiltrada = db.docentes
                    .Where(d => (string.IsNullOrEmpty(nombreBusqueda) || d.nombre.Contains(nombreBusqueda)) &&
                                (string.IsNullOrEmpty(apellidoBusqueda) || d.apellidos.Contains(apellidoBusqueda)))
                    .OrderBy(d => d.apellidos) 
                    .ThenBy(d => d.nombre)     
                    .ToList();
                gvDocentes.DataSource = listaFiltrada;
                gvDocentes.DataBind();

                if (listaFiltrada.Count == 0)
                {
                    Response.Write("<script>alert('No se encontraron coincidencias con los filtros aplicados.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error técnico al filtrar: " + ex.Message + "');</script>");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                docentes doc = new docentes(); 
                doc.nombre = txtNombre.Text;
                doc.apellidos = txtApellidos.Text;

                db.docentes.Add(doc);
                db.SaveChanges();

                CargarDocentes();
                Limpiar();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        private void Limpiar()
        {
            txtNombre.Text = string.Empty;
            txtApellidos.Text = string.Empty;
            gvDocentes.SelectedIndex = -1;
        }


        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvDocentes.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvDocentes.SelectedDataKey.Value);
                    var mat = db.docentes.FirstOrDefault(d => d.id_docente == id);
                    if (mat != null)
                    {
                        db.docentes.Remove(mat);
                        db.SaveChanges();
                        CargarDocentes();

                        txtNombre.Text = string.Empty;
                        txtApellidos.Text = string.Empty;
                        gvDocentes.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void gvDocentes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvDocentes.SelectedIndex >= 0)
            {
                int id = Convert.ToInt32(gvDocentes.SelectedDataKey.Value);
                var mat = db.docentes.FirstOrDefault(d => d.id_docente == id);
                if (mat != null)
                {
                    txtNombre.Text = mat.nombre;
                    txtApellidos.Text = mat.apellidos;
                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvDocentes.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvDocentes.SelectedDataKey.Value);
                    var doc = db.docentes.FirstOrDefault(d => d.id_docente == id);

                    if (doc != null)
                    {
                      
                        doc.nombre = txtNombre.Text.Trim();
                        doc.apellidos = txtApellidos.Text.Trim();
                        db.SaveChanges();
                        CargarDocentes();
                        Limpiar();

                        Response.Write("<script>alert('Docente actualizado correctamente.');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Por favor, selecciona un docente de la lista para actualizar.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al actualizar: " + ex.Message + "');</script>");
            }
        }

    }
 }
