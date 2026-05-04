<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="actividadu4._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="card shadow">
            <div class="card-header bg-primary text-white d-flex justify-content-between align-items-center">
                <h4 class="mb-0">Gestión de Alumnos</h4>
                
            </div>

            <div class="card-body">
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label fw-bold">Número de Control</label>
                        <asp:TextBox ID="txtControl" runat="server" CssClass="form-control" placeholder="Ej: 2024001" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label fw-bold">Nombre</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label fw-bold">Apellidos</label>
                        <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" />
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Edad</label>
                        <asp:TextBox ID="txtEdad" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Teléfono</label>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" TextMode="Phone" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Correo</label>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" TextMode="Email" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Fecha de Registro</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>

                    <div class="col-md-12 mb-4">
                        <label class="form-label fw-bold">Domicilio</label>
                        <asp:TextBox ID="txtDomicilio" runat="server" CssClass="form-control" TextMode="SingleLine" placeholder="Calle, Número y Colonia" />
                    </div>
                </div>

               <div class="border-top pt-3 d-flex justify-content-end gap-2">
              <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar (Mayores a 20)" 
               CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />

        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
        CssClass="btn btn-danger" OnClientClick="return confirm('¿Seguro que desea eliminar?');" OnClick="btnEliminar_Click" />
    
        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" 
        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
    
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Alumno" 
        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
        </div>
            </div> 
        </div>

        <div class="mt-4 card shadow">
            <div class="card-header bg-dark text-white">
                <i class="fas fa-list me-2"></i>Lista de Alumnos Registrados
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvAlumnos" runat="server" CssClass="table table-hover table-striped mb-0" GridLines="None"
                    AutoGenerateColumns="False" DataKeyNames="id_alumno" OnSelectedIndexChanged="gvAlumnos_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="id_alumno" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="numero_control" HeaderText="No. Control" />
                        <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="apellidos" HeaderText="Apellidos" />
                        <asp:BoundField DataField="edad" HeaderText="Edad" />
                        <asp:BoundField DataField="telefono" HeaderText="Teléfono" />
                        <asp:BoundField DataField="correo" HeaderText="Correo" />
                        <asp:BoundField DataField="fecha_registro" HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
