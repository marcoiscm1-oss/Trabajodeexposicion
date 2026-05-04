using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class AsistenciasPage : System.Web.UI.Page
    {
        actividadu4Entities db = new actividadu4Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarCombos();
                CargarGrid();
                txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
        }

        private void LlenarCombos()
        {
            
            var lista = db.alumno_materia_docente.Select(x => new {
                id = x.id_registro,
                Nombre = x.alumnos.nombre + " " + x.alumnos.apellidos + " - " + x.materias.nombre_corto
            }).ToList();

            ddlRegistro.DataSource = lista;
            ddlRegistro.DataValueField = "id";
            ddlRegistro.DataTextField = "Nombre";
            ddlRegistro.DataBind();
        }

        private void CargarGrid(int? idFiltro = null)
        {
            
            var query = db.Asistencias.Select(a => new {
                a.id_asistencia,
                AlumnoMateria = a.alumno_materia_docente != null ?
                                a.alumno_materia_docente.alumnos.nombre + " " + a.alumno_materia_docente.alumnos.apellidos + " (" + a.alumno_materia_docente.materias.nombre_corto + ")" :
                                "Sin asignar",
                a.fecha,
                a.estatus,
                a.id_registro
            });

            if (idFiltro.HasValue)
                query = query.Where(x => x.id_registro == idFiltro);

            gvAsistencias.DataSource = query.ToList();
            gvAsistencias.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (db == null) throw new InvalidOperationException("DbContext no inicializado.");

                int idRegistro = int.Parse(ddlRegistro.SelectedValue);
                DateTime fecha = DateTime.Parse(txtFecha.Text);
                string estatusSeleccionado = ddlEstatus.SelectedValue;
                var existe = db.Asistencias.FirstOrDefault(a => a.id_registro == idRegistro
                                                           && a.fecha == fecha);
                if (existe != null)
                {
                    Response.Write("<script>alert('Error: Este alumno ya tiene una asistencia o falta registrada en la fecha seleccionada.');</script>");
                    return; 
                }

                var nuevaAsis = new actividadu4.Asistencias
                {
                    id_registro = idRegistro,
                    fecha = fecha,
                    estatus = estatusSeleccionado
                };

                db.Asistencias.Add(nuevaAsis);
                db.SaveChanges();

                CargarGrid();
                Response.Write("<script>alert('Asistencia registrada con éxito.');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void gvAsistencias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvAsistencias.SelectedIndex >= 0)
            {
                int id = (int)gvAsistencias.SelectedDataKey.Value;
                var reg = db.Asistencias.Find(id);
                if (reg != null)
                {
                    ddlRegistro.SelectedValue = reg.id_registro.ToString();
                    txtFecha.Text = reg.fecha.ToString("yyyy-MM-dd");
                    ddlEstatus.SelectedValue = reg.estatus;
                }
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                int idRegistro = int.Parse(ddlRegistro.SelectedValue);

                var listaAsistencias = db.Asistencias
                    .Where(a => a.id_registro == idRegistro)
                    .OrderByDescending(a => a.fecha) 
                    .ThenBy(a => a.alumno_materia_docente.alumnos.apellidos)
                    .Select(a => new {
                        a.id_asistencia,
                        AlumnoMateria = a.alumno_materia_docente.alumnos.nombre + " " + a.alumno_materia_docente.alumnos.apellidos,
                        a.fecha,
                        a.estatus
                    })
                    .ToList();

                gvAsistencias.DataSource = listaAsistencias;
                gvAsistencias.DataBind();

                if (listaAsistencias.Count == 0)
                {
                    Response.Write("<script>alert('El alumno seleccionado no tiene registros de asistencia.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error al filtrar asistencias: " + ex.Message + "');</script>");
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (gvAsistencias.SelectedIndex < 0) return;
            int id = (int)gvAsistencias.SelectedDataKey.Value;
            var reg = db.Asistencias.Find(id);
            if (reg != null) { db.Asistencias.Remove(reg); db.SaveChanges(); CargarGrid(); }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (gvAsistencias.SelectedIndex < 0) return;
            int id = (int)gvAsistencias.SelectedDataKey.Value;
            var reg = db.Asistencias.Find(id);
            if (reg != null)
            {
                reg.id_registro = int.Parse(ddlRegistro.SelectedValue);
                reg.fecha = DateTime.Parse(txtFecha.Text);
                reg.estatus = ddlEstatus.SelectedValue;
                db.SaveChanges();
                CargarGrid();
            }
        }
    }
}