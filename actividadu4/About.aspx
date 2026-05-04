<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="actividadu4.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">

    <div class="card shadow">
        
     <div class="card-header bg-primary text-white">
         <h4 class="mb-0">Registro de Materias</h4>
     </div>
        </div>
     <div class="card-body">

         <div class="row">

             <!-- Clave -->
             <div class="col-md-6 mb-3">
                 <label class="form-label">Clave</label>
                 <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" />
             </div>

             <!-- Nombre corto -->
             <div class="col-md-6 mb-3">
                 <label class="form-label">Nombre corto</label>
                 <asp:TextBox ID="txtNombreCorto" runat="server" CssClass="form-control" />
             </div>

             <!-- Nombre Completo -->
             <div class="col-md-6 mb-3">
                 <label class="form-label">Nombre Completo</label>
                 <asp:TextBox ID="txtNombreCompleto" runat="server" CssClass="form-control" />
             </div>

         <!-- Botones -->
           <div class="border-top pt-3 d-flex justify-content-end gap-2">
    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" 
        CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />
    
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar Materia" 
        CssClass="btn btn-danger" 
        OnClientClick="return confirm('¿Seguro que desea eliminar?');" 
        OnClick="btnEliminar_Click" />
    
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar Materia" 
        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
    
    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Materia" 
        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
</div>
                 <div class="border-top pt-3 d-flex justify-content-end gap-2">         
         </div>
        </div>
      
      
      <div class="mt-4 card shadow">
     <div class="card-header bg-dark text-white">
         <i class="fas fa-list me-2"></i>Lista de Materias Registradas
     </div>
         <div class="card-body p-0">
         <asp:GridView ID="gvMaterias" runat="server" CssClass="table table-hover table-striped mb-0" GridLines="None"
             AutoGenerateColumns="False" DataKeyNames="id_materia" OnSelectedIndexChanged="gvMaterias_SelectedIndexChanged">
             <Columns>
                 <asp:BoundField DataField="id_materia" HeaderText="ID" ReadOnly="True" />
                 <asp:BoundField DataField="clave" HeaderText="Clave" />
                 <asp:BoundField DataField="nombre_corto" HeaderText="Nombre Corto" />
                 <asp:BoundField DataField="nombre_completo" HeaderText="Nombre Completo" />
                 <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
             </Columns>
         </asp:GridView>
  </div>
          </div>
          
</div>
    </div>
</asp:Content>

