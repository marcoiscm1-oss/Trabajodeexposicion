using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace actividadu4
{
    public partial class Cargas_Academicas : System.Web.UI.Page
    {
        actividadu4Entities db = new actividadu4Entities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
                LlenarCombos();
                
                CargarCargasAcademicas();
            }
        }
        private void LlenarCombos()
        {
        
            ddlAlumno.DataSource = db.alumnos.Select(a => new { a.id_alumno, Nombre = a.nombre + " " + a.apellidos }).ToList();
            ddlAlumno.DataValueField = "id_alumno";
            ddlAlumno.DataTextField = "Nombre";
            ddlAlumno.DataBind();

            
            ddlMateria.DataSource = db.materias.Select(m => new { m.id_materia, m.nombre_completo }).ToList();
            ddlMateria.DataValueField = "id_materia";
            ddlMateria.DataTextField = "nombre_completo";
            ddlMateria.DataBind();

          
            ddlDocente.DataSource = db.docentes.Select(d => new { d.id_docente, Nombre = d.nombre + " " + d.apellidos }).ToList();
            ddlDocente.DataValueField = "id_docente";
            ddlDocente.DataTextField = "Nombre";
            ddlDocente.DataBind();
        }
        protected void CargarCargasAcademicas()
        {
            var consulta = from amd in db.alumno_materia_docente
                           join alu in db.alumnos on amd.id_alumno equals alu.id_alumno
                           join mat in db.materias on amd.id_materia equals mat.id_materia
                           join doc in db.docentes on amd.id_docente equals doc.id_docente
                           select new
                           {
                               id_registro = amd.id_registro, 
                               Alumno = alu.nombre + " " + alu.apellidos,
                               Materia = mat.nombre_corto,
                               Docente = doc.nombre + " " + doc.apellidos
                           };

            gvCargasAcademicas.DataSource = consulta.ToList();
            gvCargasAcademicas.DataBind();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                int idSeleccionado = Convert.ToInt32(ddlAlumno.SelectedValue);
                var consultaFiltrada = from amd in db.alumno_materia_docente
                                       from alu in db.alumnos
                                       from mat in db.materias
                                       from doc in db.docentes
                                       where amd.id_alumno == alu.id_alumno   
                                          && amd.id_materia == mat.id_materia 
                                          && amd.id_docente == doc.id_docente 
                                          && amd.id_alumno == idSeleccionado   

                                       orderby alu.apellidos ascending, mat.nombre_corto ascending 

                                       select new
                                       {
                                           id_registro = amd.id_registro,
                                           Alumno = alu.nombre + " " + alu.apellidos,
                                           Materia = mat.nombre_corto,
                                           Docente = doc.nombre + " " + doc.apellidos
                                       };

                gvCargasAcademicas.DataSource = consultaFiltrada.ToList();
                gvCargasAcademicas.DataBind();

                if (!consultaFiltrada.Any())
                {
                    Response.Write("<script>alert('No hay registros para este alumno.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                alumno_materia_docente carga = new alumno_materia_docente();
                carga.id_alumno = Convert.ToInt32(ddlAlumno.SelectedValue);
                carga.id_materia = Convert.ToInt32(ddlMateria.SelectedValue);
                carga.id_docente = Convert.ToInt32(ddlDocente.SelectedValue);

                db.alumno_materia_docente.Add(carga);
                db.SaveChanges();

                CargarCargasAcademicas();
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
                if (gvCargasAcademicas.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvCargasAcademicas.SelectedDataKey.Value);
                    var carga = db.alumno_materia_docente.FirstOrDefault(d => d.id_registro == id);
                    if (carga != null)
                    {
                        carga.id_alumno = Convert.ToInt32(ddlAlumno.SelectedValue);
                        carga.id_materia = Convert.ToInt32(ddlMateria.SelectedValue);
                        carga.id_docente = Convert.ToInt32(ddlDocente.SelectedValue);
                        db.SaveChanges();
                        CargarCargasAcademicas();
                    }
                }
            }
            catch (Exception ex) { /* alert error */ }
        }

        protected void gvCargasAcademicas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvCargasAcademicas.SelectedIndex >= 0)
            {
                int id = Convert.ToInt32(gvCargasAcademicas.SelectedDataKey.Value);
                var carga = db.alumno_materia_docente.FirstOrDefault(d => d.id_registro == id);
                if (carga != null)
                {
                    ddlAlumno.SelectedValue = carga.id_alumno.ToString();
                    ddlMateria.SelectedValue = carga.id_materia.ToString();
                    ddlDocente.SelectedValue = carga.id_docente.ToString();
                }
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (gvCargasAcademicas.SelectedIndex >= 0)
                {
                    int id = Convert.ToInt32(gvCargasAcademicas.SelectedDataKey.Value);
                    var carga = db.alumno_materia_docente.FirstOrDefault(d => d.id_registro == id);
                    if (carga != null)
                    {
                        db.alumno_materia_docente.Remove(carga);
                        db.SaveChanges();
                        CargarCargasAcademicas();
                        gvCargasAcademicas.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex) { /* alert error */ }
        }
    }
}