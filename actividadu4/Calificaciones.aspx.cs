using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class CalificacionesPage : System.Web.UI.Page
    {
        actividadu4Entities db = new actividadu4Entities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarCombos();
                CargarCalificaciones();
            }
        }

        private void LlenarCombos()
        {
            var lista = db.alumno_materia_docente.Select(x => new {
                id = x.id_registro,
                Nombre = x.alumnos.nombre + " " + x.alumnos.apellidos
                         + " - " + x.materias.nombre_corto
            }).ToList();

            ddlRegistro.DataSource = lista;
            ddlRegistro.DataValueField = "id";
            ddlRegistro.DataTextField = "Nombre";
            ddlRegistro.DataBind();
        }

        void CargarCalificaciones()
        {
            var lista = db.Calificaciones.OrderByDescending(c => c.id_calificacion).ToList();
            gvCalificaciones.DataSource = lista;
            gvCalificaciones.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                actividadu4.Calificaciones cal = new actividadu4.Calificaciones();

                cal.id_registro = int.Parse(ddlRegistro.SelectedValue);
                cal.unidad1 = decimal.Parse(txtUnidad1.Text);
                cal.unidad2 = decimal.Parse(txtUnidad2.Text);
                cal.unidad3 = decimal.Parse(txtUnidad3.Text);
                cal.unidad4 = decimal.Parse(txtUnidad4.Text);
                decimal prom = (cal.unidad1 + cal.unidad2 + cal.unidad3 + cal.unidad4) / 4m;
                cal.promedio = prom;
                cal.estatus = prom >= 60 ? "Aprobado" : "Reprobado";

                db.Calificaciones.Add(cal);
                db.SaveChanges();

                CargarCalificaciones();
                LimpiarCampos();
                Response.Write("<script>alert('Guardado exitosamente');</script>");
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                Response.Write("<script>alert('Error al guardar: " + msg.Replace("'", "") + "');</script>");
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvCalificaciones.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvCalificaciones.SelectedDataKey.Value);
                    var cal = db.Calificaciones.FirstOrDefault(d => d.id_calificacion == id);

                    if (cal != null)
                    {
                        cal.id_registro = int.Parse(ddlRegistro.SelectedValue);
                        cal.unidad1 = decimal.Parse(txtUnidad1.Text);
                        cal.unidad2 = decimal.Parse(txtUnidad2.Text);
                        cal.unidad3 = decimal.Parse(txtUnidad3.Text);
                        cal.unidad4 = decimal.Parse(txtUnidad4.Text);

                        decimal prom = (cal.unidad1 + cal.unidad2 + cal.unidad3 + cal.unidad4) / 4m;
                        cal.promedio = prom;
                        cal.estatus = prom >= 60 ? "Aprobado" : "Reprobado";

                        db.SaveChanges();
                        CargarCalificaciones();
                        LimpiarCampos();
                        Response.Write("<script>alert('Actualizado con éxito');</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al actualizar: " + ex.Message + "');</script>");
            }
        }

        protected void gvCalificaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvCalificaciones.SelectedIndex >= 0)
            {
                int id = Convert.ToInt32(gvCalificaciones.SelectedDataKey.Value);
                var cal = db.Calificaciones.FirstOrDefault(d => d.id_calificacion == id);
                if (cal != null)
                {
                    ddlRegistro.SelectedValue = cal.id_registro.ToString();
                    txtUnidad1.Text = cal.unidad1.ToString();
                    txtUnidad2.Text = cal.unidad2.ToString();
                    txtUnidad3.Text = cal.unidad3.ToString();
                    txtUnidad4.Text = cal.unidad4.ToString();
                }
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvCalificaciones.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvCalificaciones.SelectedDataKey.Value);
                    var cal = db.Calificaciones.FirstOrDefault(d => d.id_calificacion == id);
                    if (cal != null)
                    {
                        db.Calificaciones.Remove(cal);
                        db.SaveChanges();
                        CargarCalificaciones();
                        LimpiarCampos();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        private void LimpiarCampos()
        {
            if (ddlRegistro.Items.Count > 0) ddlRegistro.SelectedIndex = 0;
            txtUnidad1.Text = string.Empty;
            txtUnidad2.Text = string.Empty;
            txtUnidad3.Text = string.Empty;
            txtUnidad4.Text = string.Empty;
            gvCalificaciones.SelectedIndex = -1;
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                int idBusqueda = int.Parse(ddlRegistro.SelectedValue);

                var listaFiltrada = db.Calificaciones
                    .Where(c => c.id_registro == idBusqueda)
                    .OrderByDescending(c => c.promedio)
                    .ToList();

                gvCalificaciones.DataSource = listaFiltrada;
                gvCalificaciones.DataBind();

                if (listaFiltrada.Count == 0)
                {
                    Response.Write("<script>alert('No hay calificaciones para este registro.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }
    }
}