<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Calificaciones.aspx.cs" Inherits="actividadu4.CalificacionesPage" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="card shadow">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Registro de Calificaciones</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-12 mb-3">
                        <label class="form-label fw-bold">Asignación (Alumno - Materia)</label>
                        <asp:DropDownList ID="ddlRegistro" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Unidad 1</label>
                        <asp:TextBox ID="txtUnidad1" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Unidad 2</label>
                        <asp:TextBox ID="txtUnidad2" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Unidad 3</label>
                        <asp:TextBox ID="txtUnidad3" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Unidad 4</label>
                        <asp:TextBox ID="txtUnidad4" runat="server" CssClass="form-control" TextMode="Number" />
                    </div>
                </div>

                <div class="border-top pt-3 d-flex justify-content-end gap-2">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" 
                        CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
                        CssClass="btn btn-danger" OnClientClick="return confirm('¿Seguro que desea eliminar?');" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" 
                        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Calificación" 
                        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>

        <div class="mt-4 card shadow">
            <div class="card-header bg-dark text-white">
                <i class="fas fa-list me-2"></i>Lista de Calificaciones Registradas
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvCalificaciones" runat="server" 
                    CssClass="table table-hover table-striped mb-0" GridLines="None"
                    AutoGenerateColumns="False" DataKeyNames="id_calificacion" 
                    OnSelectedIndexChanged="gvCalificaciones_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="id_calificacion" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="id_registro" HeaderText="ID Asignación" />
                        <asp:BoundField DataField="unidad1" HeaderText="U1" />
                        <asp:BoundField DataField="unidad2" HeaderText="U2" />
                        <asp:BoundField DataField="unidad3" HeaderText="U3" />
                        <asp:BoundField DataField="unidad4" HeaderText="U4" />
                        <asp:BoundField DataField="promedio" HeaderText="Promedio" />
                        <asp:BoundField DataField="estatus" HeaderText="Estatus" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>