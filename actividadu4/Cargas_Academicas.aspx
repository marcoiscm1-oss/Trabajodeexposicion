<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cargas_Academicas.aspx.cs" Inherits="actividadu4.Cargas_Academicas" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">

    <div class="card shadow">
        
     <div class="card-header bg-primary text-white">
         <h4 class="mb-0">Registro de Cargas Academicas</h4>
     </div>
        </div>
     <div class="card-body">

         <div class="row">

         <div class="row">
    <div class="col-md-4">
        <label>Alumno:</label>
        <asp:DropDownList ID="ddlAlumno" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="col-md-4">
        <label>Materia:</label>
        <asp:DropDownList ID="ddlMateria" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="col-md-4">
        <label>Docente:</label>
        <asp:DropDownList ID="ddlDocente" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
</div>

         <!-- Botones -->
         <div class="border-top pt-3 d-flex justify-content-end gap-2">
    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar por Alumno" 
        CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />

    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar Carga" 
        CssClass="btn btn-danger" OnClientClick="return confirm('¿Seguro que desea eliminar?');" OnClick="btnEliminar_Click" />
    
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar Carga" 
        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
    
    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Carga" 
        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
</div>
         </div>
      
      
      <div class="mt-4 card shadow">
     <div class="card-header bg-dark text-white">
         <i class="fas fa-list me-2"></i>Lista de Cargas Academicas Registradas
     </div>
         <div class="card-body p-0">
        <asp:GridView ID="gvCargasAcademicas" runat="server" CssClass="table table-hover table-striped mb-0" 
    GridLines="None" AutoGenerateColumns="False" DataKeyNames="id_registro" 
    OnSelectedIndexChanged="gvCargasAcademicas_SelectedIndexChanged">
    
    <Columns>
        <asp:BoundField DataField="id_registro" HeaderText="ID" ReadOnly="True" />
        <asp:BoundField DataField="Alumno" HeaderText="Alumno" />
        <asp:BoundField DataField="Materia" HeaderText="Materia" />
        <asp:BoundField DataField="Docente" HeaderText="Docente" />
        
        <%-- El CommandField DEBE estar antes del cierre de Columns --%>
        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
    </Columns>

</asp:GridView>
  </div>
          </div>
          </div>
        </div>
</asp:Content>

