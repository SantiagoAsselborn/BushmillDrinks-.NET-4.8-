Imports System.Drawing.Imaging


Public Class FormMenu
    Private ToolTip1 As New ToolTip()
    ' ========= utilidades =========

    Private Function ToGray(img As Image) As Image
        If img Is Nothing Then Return Nothing
        Dim gray As New Bitmap(img.Width, img.Height)
        Using g = Graphics.FromImage(gray)
            ' Dibujar fondo negro sólido
            g.FillRectangle(Brushes.Black, New Rectangle(0, 0, img.Width, img.Height))

            ' Dibujar la imagen con muy poca opacidad (como un fantasma)
            Using ia As New ImageAttributes()
                ' Matriz para hacer la imagen casi transparente sobre fondo negro
                Dim m As New ColorMatrix(New Single()() {
                New Single() {1, 0, 0, 0, 0},
                New Single() {0, 1, 0, 0, 0},
                New Single() {0, 0, 1, 0, 0},
                New Single() {0, 0, 0, 0.2F, 0},  ' Solo 20% de opacidad
                New Single() {0, 0, 0, 0, 1}
            })
                ia.SetColorMatrix(m)
                g.DrawImage(img, New Rectangle(0, 0, img.Width, img.Height),
                        0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia)
            End Using
        End Using
        Return gray
    End Function

    Private Function ToDisabledPattern(img As Image) As Image
        If img Is Nothing Then Return Nothing

        Dim result As New Bitmap(img.Width, img.Height)
        Using g = Graphics.FromImage(result)
            ' Dibujar la imagen original en escala de grises claros primero
            Dim m As New ColorMatrix(New Single()() {
            New Single() {0.6F, 0.6F, 0.6F, 0, 0},
            New Single() {0.6F, 0.6F, 0.6F, 0, 0},
            New Single() {0.6F, 0.6F, 0.6F, 0, 0},
            New Single() {0, 0, 0, 1, 0},
            New Single() {0, 0, 0, 0, 1}
        })
            Using ia As New ImageAttributes()
                ia.SetColorMatrix(m)
                g.DrawImage(img, New Rectangle(0, 0, img.Width, img.Height),
                        0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia)
            End Using

            ' Dibujar líneas diagonales rojas
            Using pen As New Pen(Color.Red, 2)
                pen.DashStyle = Drawing2D.DashStyle.Dash
                Dim spacing As Integer = 8
                For i As Integer = -img.Height To img.Width Step spacing
                    g.DrawLine(pen, i, 0, i + img.Height, img.Height)
                Next
            End Using
        End Using
        Return result
    End Function

    Private Sub ApplyButtonState(btn As Button, enabledState As Boolean)
        btn.Enabled = enabledState
        btn.Cursor = If(enabledState, Cursors.Hand, Cursors.No)

        ' Guardar propiedades originales si es la primera vez
        If btn.Tag Is Nothing Then
            Dim originalProps As New Dictionary(Of String, Object)
            originalProps.Add("Text", btn.Text)
            originalProps.Add("ForeColor", btn.ForeColor)
            originalProps.Add("BorderColor", btn.FlatAppearance.BorderColor)
            originalProps.Add("BorderSize", btn.FlatAppearance.BorderSize)
            btn.Tag = originalProps
        End If

        If enabledState Then
            ' Restaurar apariencia normal
            Dim originalProps = CType(btn.Tag, Dictionary(Of String, Object))
            btn.ForeColor = CType(originalProps("ForeColor"), Color)
            btn.FlatAppearance.BorderColor = CType(originalProps("BorderColor"), Color)
            btn.FlatAppearance.BorderSize = CInt(originalProps("BorderSize"))
            btn.Text = originalProps("Text").ToString()
            btn.Font = New Font(btn.Font, FontStyle.Regular)
        Else
            ' Aplicar apariencia deshabilitada SIN cambiar BackColor
            btn.ForeColor = Color.Gray
            btn.FlatAppearance.BorderColor = Color.Red
            btn.FlatAppearance.BorderSize = 2
            btn.Font = New Font(btn.Font, FontStyle.Strikeout) ' Texto tachado
        End If
    End Sub

    Private Sub SetAllDisabled()
        ApplyButtonState(BUsuarios, False)
        ApplyButtonState(BBuckup, False)
        ApplyButtonState(BReportes, False)
        ApplyButtonState(BProductos, False)
        ApplyButtonState(BClientes, False)
        ApplyButtonState(BVentas, False)
    End Sub

    Private Sub HabilitarPorRol(rol As String)
        SetAllDisabled()

        Select Case rol
            Case "gerente"
                ApplyButtonState(BUsuarios, True)
                ApplyButtonState(BBuckup, True)
                ApplyButtonState(BReportes, True)

            Case "administrador"
                ApplyButtonState(BProductos, True)
                ApplyButtonState(BReportes, True)

            Case "vendedor"
                ApplyButtonState(BClientes, True)
                ApplyButtonState(BVentas, True)
                ApplyButtonState(BReportes, True)

            Case Else
                ' sin sesión válida: todo deshabilitado
        End Select
    End Sub

    ' ========= carga del menú =========
    Private Sub FormMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' mensaje opcional
        ToolTip1.IsBalloon = True
        ToolTip1.ToolTipIcon = ToolTipIcon.Warning

        ' Luego aplicar la lógica normal
        HabilitarPorRol(SessionUser.Rol)
    End Sub

    ' ========= navegación =========
    Private Sub AbrirFormularioEnPanel(formHijo As Form)
        PanelGeneral.Controls.Clear()
        formHijo.TopLevel = False
        formHijo.FormBorderStyle = FormBorderStyle.None
        formHijo.Dock = DockStyle.Fill
        PanelGeneral.Controls.Add(formHijo)
        formHijo.Show()
    End Sub

    Private Sub BUsuarios_Click(sender As Object, e As EventArgs) Handles BUsuarios.Click
        AbrirFormularioEnPanel(New FormUsuarios())
    End Sub

    Private Sub BBuckup_Click(sender As Object, e As EventArgs) Handles BBuckup.Click
        AbrirFormularioEnPanel(New FormBackUp())
    End Sub

    Private Sub BVentas_Click(sender As Object, e As EventArgs) Handles BVentas.Click
        AbrirFormularioEnPanel(New FormVentas())
    End Sub

    Private Sub BClientes_Click(sender As Object, e As EventArgs) Handles BClientes.Click
        AbrirFormularioEnPanel(New FormClientes())
    End Sub

    Private Sub BProductos_Click(sender As Object, e As EventArgs) Handles BProductos.Click
        AbrirFormularioEnPanel(New FormProductos())
    End Sub

    Private Sub BReportes_Click(sender As Object, e As EventArgs) Handles BReportes.Click
        AbrirFormularioEnPanel(New FormReportes())
    End Sub

    ' ========= BOTÓN SALIR ACTUALIZADO =========
    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        ' Preguntar confirmación antes de salir
        Dim resultado As DialogResult = MessageBox.Show(
            "¿Está seguro que desea cerrar sesión?",
            "Confirmar cierre de sesión",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If resultado = DialogResult.Yes Then
            CerrarSesion()
        End If
    End Sub

    Private Sub CerrarSesion()
        ' Limpiar datos de sesión
        SessionUser.Usuario = Nothing
        SessionUser.Nombre = Nothing
        SessionUser.Rol = Nothing
        SessionUser.Estado = Nothing

        ' Cerrar este formulario
        Me.Hide()

        ' Mostrar formulario de login
        Dim formLogin As New FormLogin()
        formLogin.Show()

        ' Opcional: limpiar el panel si hay algún formulario abierto
        PanelGeneral.Controls.Clear()
    End Sub

    ' Opcional: Manejar el cierre del formulario con la X
    Private Sub FormMenu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Si el usuario cierra con la X, preguntar si quiere cerrar sesión
        If e.CloseReason = CloseReason.UserClosing Then
            Dim resultado As DialogResult = MessageBox.Show(
                "¿Desea cerrar sesión y salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If resultado = DialogResult.Yes Then
                CerrarSesion()
                Application.Exit() ' Cerrar completamente la aplicación
            Else
                e.Cancel = True ' Cancelar el cierre
            End If
        End If
    End Sub
End Class
