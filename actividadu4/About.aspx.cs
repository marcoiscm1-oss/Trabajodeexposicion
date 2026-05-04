using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class About : Page
    {
        actividadu4Entities db = new actividadu4Entities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarMaterias();
            }
        }

        protected void CargarMaterias()
        {
            var lista = db.materias.OrderBy(m => m.nombre_corto).ToList();
            gvMaterias.DataSource = lista;
            gvMaterias.DataBind();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                string claveBusqueda = txtClave.Text.Trim();
                string nombreBusqueda = txtNombreCorto.Text.Trim();
                var listaFiltrada = db.materias
                    .Where(m => (string.IsNullOrEmpty(claveBusqueda) || m.clave.Contains(claveBusqueda)) &&
                                (string.IsNullOrEmpty(nombreBusqueda) || m.nombre_corto.Contains(nombreBusqueda)))
                    .OrderBy(m => m.nombre_completo) 
                    .ToList();

                gvMaterias.DataSource = listaFiltrada;
                gvMaterias.DataBind();

                if (listaFiltrada.Count == 0)
                {
                    Response.Write("<script>alert('No se encontraron materias con esos criterios.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al filtrar: " + ex.Message + "');</script>");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                materias mat = new materias();
                mat.clave = txtClave.Text.Trim();
                mat.nombre_corto = txtNombreCorto.Text.Trim();
                mat.nombre_completo = txtNombreCompleto.Text.Trim();

                db.materias.Add(mat);
                db.SaveChanges();

                CargarMaterias();
                LimpiarCampos();
                Response.Write("<script>alert('Materia guardada con éxito.');</script>");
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
                if (gvMaterias.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvMaterias.SelectedDataKey.Value);
                    var mat = db.materias.FirstOrDefault(d => d.id_materia == id);
                    if (mat != null)
                    {
                        mat.clave = txtClave.Text.Trim();
                        mat.nombre_corto = txtNombreCorto.Text.Trim();
                        mat.nombre_completo = txtNombreCompleto.Text.Trim();

                        db.SaveChanges();
                        CargarMaterias();
                        LimpiarCampos();
                        Response.Write("<script>alert('Materia actualizada correctamente.');</script>");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Seleccione una materia para actualizar.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvMaterias.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvMaterias.SelectedDataKey.Value);
                    var mat = db.materias.FirstOrDefault(d => d.id_materia == id);
                    if (mat != null)
                    {
                        db.materias.Remove(mat);
                        db.SaveChanges();
                        CargarMaterias();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void gvMaterias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvMaterias.SelectedIndex >= 0)
            {
                int id = Convert.ToInt32(gvMaterias.SelectedDataKey.Value);
                var mat = db.materias.FirstOrDefault(d => d.id_materia == id);
                if (mat != null)
                {
                    txtClave.Text = mat.clave;
                    txtNombreCorto.Text = mat.nombre_corto;
                    txtNombreCompleto.Text = mat.nombre_completo;
                }
            }
        }

        private void LimpiarCampos()
        {
            txtClave.Text = string.Empty;
            txtNombreCorto.Text = string.Empty;
            txtNombreCompleto.Text = string.Empty;
            gvMaterias.SelectedIndex = -1;
        }
    }
}