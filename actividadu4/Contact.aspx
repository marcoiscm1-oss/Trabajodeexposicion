<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="actividadu4.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="container mt-5">
        <div class="card shadow">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Registro de Docentes</h4>
            </div>

            <div class="card-body">
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="form-label fw-bold">Nombre</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ingrese nombre(s)" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label fw-bold">Apellidos</label>
                        <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" placeholder="Ingrese apellidos" />
                    </div>
                </div>

               <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" 
                 CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />

                <div class="d-flex justify-content-end gap-2 border-top pt-3">
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar Docente" 
                        CssClass="btn btn-danger" OnClick="btnEliminar_Click" 
                         />
                    
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" 
                        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
                    
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Docente" 
                        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>

        <br />

        <div class="card shadow">
            <div class="card-header bg-dark text-white">
                <i class="fas fa-chalkboard-teacher me-2"></i>Lista de Docentes
            </div>
            <div class="card-body">
                <asp:GridView ID="gvDocentes" runat="server" CssClass="table table-bordered table-striped table-hover mb-0"
                    AutoGenerateColumns="False" DataKeyNames="id_docente" OnSelectedIndexChanged="gvDocentes_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="id_docente" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="apellidos" HeaderText="Apellidos" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>



