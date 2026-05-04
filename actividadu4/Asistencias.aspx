<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Asistencias.aspx.cs" Inherits="actividadu4.AsistenciasPage" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="card shadow">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Control de Asistencias</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6 mb-3">
                        <label class="form-label fw-bold">Asignación (Alumno - Materia)</label>
                        <asp:DropDownList ID="ddlRegistro" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Fecha</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>

                    <div class="col-md-3 mb-3">
                        <label class="form-label fw-bold">Estatus</label>
                        <asp:DropDownList ID="ddlEstatus" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Asistencia" Value="Asistencia"></asp:ListItem>
                            <asp:ListItem Text="Falta" Value="Falta"></asp:ListItem>
                            <asp:ListItem Text="Retardo" Value="Retardo"></asp:ListItem>
                            <asp:ListItem Text="Justificado" Value="Justificado"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="border-top pt-3 d-flex justify-content-end gap-2">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" 
                        CssClass="btn btn-secondary" OnClick="btnFiltrar_Click" />
                    
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" 
                        CssClass="btn btn-danger" OnClientClick="return confirm('¿Borrar registro de asistencia?');" OnClick="btnEliminar_Click" />
                    
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" 
                        CssClass="btn btn-info text-white" OnClick="btnActualizar_Click" />
                    
                    <asp:Button ID="btnGuardar" runat="server" Text="Registrar Asistencia" 
                        CssClass="btn btn-success px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>

        <div class="mt-4 card shadow">
            <div class="card-header bg-dark text-white">
                <i class="fas fa-calendar-check me-2"></i>Historial de Asistencias
            </div>
            <div class="card-body p-0">
                <asp:GridView ID="gvAsistencias" runat="server" CssClass="table table-hover table-striped mb-0" 
                    GridLines="None" AutoGenerateColumns="False" DataKeyNames="id_asistencia" 
                    OnSelectedIndexChanged="gvAsistencias_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="id_asistencia" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="AlumnoMateria" HeaderText="Alumno - Materia" />
                        <asp:BoundField DataField="fecha" HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="estatus" HeaderText="Estatus" />
                        <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>