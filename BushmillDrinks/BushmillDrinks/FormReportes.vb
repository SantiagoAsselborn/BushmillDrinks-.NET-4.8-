Imports System.Data.SqlClient
Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.draw
Public Class FormReportes

    Private ConnStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("BushmillDb").ConnectionString

    Private Sub FormReportes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim hoy = Date.Today
        DPDesde.Value = New Date(hoy.Year, hoy.Month, 1)
        DPHasta.Value = DPDesde.Value.AddMonths(1).AddDays(-1)
        PrepararTabsPorRol()
        CargarReportes()
        If SessionUser.Rol.ToLower() = "gerente" Then
            CargarVendedores()
        End If
    End Sub

    Private Sub BActualizar_Click(sender As Object, e As EventArgs) Handles BActualizar.Click
        CargarReportes()
    End Sub

    ' ------------------ CONTROL POR ROL ------------------
    Private Sub PrepararTabsPorRol()
        For Each tp As TabPage In TC.TabPages
            tp.Parent = Nothing
        Next

        Dim rol As String = If(SessionUser.Rol, "").ToLower()

        Select Case rol
            Case "gerente"
                TPGerencia.Parent = TC
                ' El gerente puede ver el reporte de vendedores, pero con búsqueda por usuario
                TPVendedor.Parent = TC
            Case "administrador"
                TPAdmin.Parent = TC
            Case "vendedor"
                TPVendedor.Parent = TC
            Case Else
                TPVendedor.Parent = TC
        End Select

        ' Mostrar combo de vendedores solo si el rol es gerente
        CBVendedores.Visible = (SessionUser.Rol.ToLower() = "gerente")
    End Sub

    Private Sub CargarReportes()
        Dim d As Date = DPDesde.Value.Date
        Dim h As Date = DPHasta.Value.Date
        Dim rol As String = SessionUser.Rol.ToLower()

        ' GERENTE → ve gerencia + vendedor seleccionado
        If rol = "gerente" Then
            CargarGerencia(d, h)

            ' Solo carga el vendedor si se seleccionó en el ComboBox
            If Not String.IsNullOrEmpty(CBVendedores.Text) Then
                CargarVendedor(d, h, CBVendedores.Text)
            End If
        End If

        ' ADMINISTRADOR → solo ve su sección admin
        If rol = "administrador" Then
            CargarAdmin(d, h)
        End If

        ' VENDEDOR → solo ve sus propios datos
        If rol = "vendedor" Then
            CargarVendedor(d, h, SessionUser.Usuario)
        End If
    End Sub

    ' ------------------ REPORTES ------------------

    ' === GERENTE ===
    Private Sub CargarGerencia(desde As Date, hasta As Date)
        Dim dtGanancias As New DataTable()
        Dim totalGanancias As Decimal = 0D
        Dim totalStock As Integer = 0
        Dim mejorVendedor As String = "—"

        Using cn As New SqlConnection(ConnStr)
            cn.Open()

            ' 1️⃣ Ganancias diarias
            Dim sqlGanancias As String = "
            SELECT CAST(v.fecha AS DATE) AS Dia,
                   SUM(v.total_venta - (d.cantidad * p.precio * 0.6)) AS Ganancia
            FROM Venta v
            INNER JOIN DetalleVenta d ON v.num_venta = d.num_venta
            INNER JOIN Producto p ON d.id_producto = p.id_producto
            WHERE v.fecha BETWEEN @d AND @h
            GROUP BY CAST(v.fecha AS DATE)
            ORDER BY Dia ASC;"

            Using da As New SqlDataAdapter(sqlGanancias, cn)
                da.SelectCommand.Parameters.AddWithValue("@d", desde)
                da.SelectCommand.Parameters.AddWithValue("@h", hasta)
                da.Fill(dtGanancias)
            End Using

            ' Total de ganancias en el rango
            If dtGanancias.Rows.Count > 0 Then
                totalGanancias = Convert.ToDecimal(dtGanancias.Compute("SUM(Ganancia)", ""))
            End If

            ' 2️⃣ Stock total
            Dim cmdStock As New SqlCommand("SELECT SUM(stock) FROM Producto;", cn)
            Dim totalStockObj = cmdStock.ExecuteScalar()
            totalStock = If(IsDBNull(totalStockObj), 0, Convert.ToInt32(totalStockObj))

            ' 3️⃣ Mejor vendedor
            Dim cmdTopVend As New SqlCommand("
            SELECT TOP 1 v.nombre_usuario, COUNT(*) AS Ventas
            FROM Venta v
            WHERE v.fecha BETWEEN @d AND @h
            GROUP BY v.nombre_usuario
            ORDER BY COUNT(*) DESC;", cn)
            cmdTopVend.Parameters.AddWithValue("@d", desde)
            cmdTopVend.Parameters.AddWithValue("@h", hasta)

            Dim rdr As SqlDataReader = cmdTopVend.ExecuteReader()
            If rdr.Read() Then
                mejorVendedor = rdr("nombre_usuario").ToString()
            End If
            rdr.Close()
        End Using

        ' --- Actualizar labels ---
        L_TOTALGAN.Text = FormatCurrency(totalGanancias)
        L_TOTALSTOCK.Text = totalStock.ToString()
        L_TOPVEND.Text = mejorVendedor

        ' === GRAFICO 1: GANANCIAS DIARIAS ===
        CGerencia1.Series.Clear()
        CGerencia1.ChartAreas.Clear()
        CGerencia1.Titles.Clear()

        Dim area1 As New ChartArea("Area1")
        area1.AxisX.Title = "Días"
        area1.AxisY.Title = "Ganancia ($)"
        CGerencia1.ChartAreas.Add(area1)

        Dim serie1 As New Series("Ganancias")
        serie1.ChartType = SeriesChartType.Line
        serie1.BorderWidth = 3
        serie1.Color = Color.SeaGreen
        serie1.MarkerStyle = MarkerStyle.Circle
        serie1.IsValueShownAsLabel = True
        serie1.Font = New System.Drawing.Font("Segoe UI", 8, FontStyle.Bold)
        serie1.LabelForeColor = Color.Black

        For Each row As DataRow In dtGanancias.Rows
            serie1.Points.AddXY(CDate(row("Dia")).ToString("dd/MM"), Convert.ToDecimal(row("Ganancia")))
        Next

        CGerencia1.Series.Add(serie1)
        CGerencia1.Titles.Add(New Title("Ganancias diarias", Docking.Top, New System.Drawing.Font("Segoe UI", 11, FontStyle.Bold), Color.Black))

        ' === GRAFICO 2: STOCK TOTAL ===
        CGerencia2.Series.Clear()
        CGerencia2.ChartAreas.Clear()
        CGerencia2.Titles.Clear()

        Dim area2 As New ChartArea("Area2")
        area2.AxisX.Title = "Días"
        area2.AxisY.Title = "Stock total"
        CGerencia2.ChartAreas.Add(area2)

        Dim serie2 As New Series("Stock")
        serie2.ChartType = SeriesChartType.RangeColumn
        serie2.Color = Color.MediumSlateBlue
        serie2.IsValueShownAsLabel = True
        serie2.LabelForeColor = Color.Black
        serie2.Font = New System.Drawing.Font("Segoe UI", 8, FontStyle.Bold)

        ' Para simular el "histórico de stock", lo haremos estático (igual valor por día)
        For Each row As DataRow In dtGanancias.Rows
            serie2.Points.AddXY(CDate(row("Dia")).ToString("dd/MM"), totalStock)
        Next

        CGerencia2.Series.Add(serie2)
        CGerencia2.Titles.Add(New Title("Evolución del stock", Docking.Top, New System.Drawing.Font("Segoe UI", 11, FontStyle.Bold), Color.Black))
    End Sub

    ' === ADMINISTRADOR ===
    Private Sub CargarAdmin(desde As Date, hasta As Date)
        Dim dt As New DataTable()

        Using cn As New SqlConnection(ConnStr)
            cn.Open()

            ' --- 1️⃣ Top 10 productos más vendidos (marca + nombre) ---
            Dim sqlTop As String = "
            SELECT TOP 10 
                   (m.nombre + ' ' + p.nombre) AS Producto,
                   SUM(d.cantidad) AS Cantidad
            FROM DetalleVenta d
            INNER JOIN Producto p ON d.id_producto = p.id_producto
            INNER JOIN Marca m ON p.id_marca = m.id_marca
            INNER JOIN Venta v ON d.num_venta = v.num_venta
            WHERE v.fecha BETWEEN @d AND @h
            GROUP BY m.nombre, p.nombre
            ORDER BY SUM(d.cantidad) DESC;"

            Using da As New SqlDataAdapter(sqlTop, cn)
                da.SelectCommand.Parameters.AddWithValue("@d", desde)
                da.SelectCommand.Parameters.AddWithValue("@h", hasta)
                da.Fill(dt)
            End Using

            ' --- 2️⃣ Cantidad de bebidas sin stock ---
            Dim cmdSinStock As New SqlCommand("SELECT COUNT(*) FROM Producto WHERE stock = 0", cn)
            Dim sinStock As Integer = Convert.ToInt32(cmdSinStock.ExecuteScalar())

            ' --- 3️⃣ Stock total de todas las bebidas ---
            Dim cmdTotalStock As New SqlCommand("SELECT SUM(stock) FROM Producto", cn)
            Dim totalStockObj = cmdTotalStock.ExecuteScalar()
            Dim totalStock As Integer = If(IsDBNull(totalStockObj), 0, Convert.ToInt32(totalStockObj))

            ' --- 4️⃣ Bebida más vendida (marca + nombre) ---
            Dim bebidaTop As String = ""
            If dt.Rows.Count > 0 Then
                bebidaTop = dt.Rows(0)("Producto").ToString()
            End If

            ' --- Actualizar labels ---
            L_SINSTOCK.Text = sinStock.ToString()
            L_STOCKTOTAL.Text = totalStock.ToString()
            L_NOMBRETOP.Text = If(String.IsNullOrEmpty(bebidaTop), "—", bebidaTop)
        End Using

        ' --- Mostrar tabla en DGV ---
        DGVAdmin.DataSource = dt
        Autoajustar(DGVAdmin)

        ' === GRAFICO PIRAMIDAL ===
        CAdmin.Series.Clear()
        CAdmin.ChartAreas.Clear()

        Dim area As New ChartArea("Main")
        area.Area3DStyle.Enable3D = False
        CAdmin.ChartAreas.Add(area)

        Dim seriePiramide As New Series("Top 10 productos")
        seriePiramide.ChartType = SeriesChartType.Pyramid
        seriePiramide("PyramidLabelStyle") = "Outside"
        seriePiramide("PyramidOutsideLabelPlacement") = "Right"
        seriePiramide("PyramidValueType") = "Linear"
        seriePiramide("PyramidPointGap") = "2"
        seriePiramide("PyramidMinPointHeight") = "1"
        seriePiramide("Pyramid3D") = "false"
        seriePiramide.IsValueShownAsLabel = True
        seriePiramide.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
        seriePiramide.LabelForeColor = Color.Black
        seriePiramide.Label = "#VALX (#VALY)"

        ' --- 🔁 Invertimos el orden: más vendidos arriba ---
        For Each row As DataRow In dt.Rows.Cast(Of DataRow).Reverse()
            Dim nombreCompleto As String = row("Producto").ToString()
            Dim cantidad As Double = Convert.ToDouble(row("Cantidad"))
            seriePiramide.Points.AddXY(nombreCompleto, cantidad)
        Next

        CAdmin.Series.Add(seriePiramide)

        ' --- Título del gráfico ---
        CAdmin.Titles.Clear()
        Dim titulo As New Title("Top 10 bebidas más vendidas", Docking.Top, New System.Drawing.Font("Segoe UI", 11, FontStyle.Bold), Color.Black)
        CAdmin.Titles.Add(titulo)
    End Sub




    ' === VENDEDOR ===
    Private Sub CargarVendedor(desde As Date, hasta As Date, usuario As String)
        If SessionUser.Rol.ToLower() = "gerente" Then
            usuario = CBVendedores.SelectedItem?.ToString()
        End If

        If String.IsNullOrEmpty(usuario) Then
            MessageBox.Show("No se ha seleccionado un usuario válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' === VARIABLES ===
        Dim dtGrafico As New DataTable()
        Dim dtVentas As New DataTable()
        Dim ingresosBrutos As Decimal = 0D
        Dim totalVentas As Integer = 0
        Dim productosVendidos As Integer = 0

        Using cn As New SqlConnection(ConnStr)
            cn.Open()

            ' === CONSULTA PARA EL GRÁFICO (AGRUPADA POR DÍA) ===
            Dim sqlGrafico As String =
        "SELECT CAST(v.fecha AS DATE) AS Día,
                SUM(v.total_venta) AS Monto
         FROM Venta v
         WHERE v.nombre_usuario = @u
         AND v.fecha BETWEEN @d AND @h
         GROUP BY CAST(v.fecha AS DATE)
         ORDER BY Día ASC;"

            Using da As New SqlDataAdapter(sqlGrafico, cn)
                da.SelectCommand.Parameters.AddWithValue("@u", usuario)
                da.SelectCommand.Parameters.AddWithValue("@d", desde)
                da.SelectCommand.Parameters.AddWithValue("@h", hasta)
                da.Fill(dtGrafico)
            End Using

            ' === CONSULTA PARA EL DATAGRID (VENTAS INDIVIDUALES) ===
            Dim sqlVentas As String =
        "SELECT v.num_venta,
                v.fecha,
                c.nombre AS Cliente,
                v.total_venta AS Monto
         FROM Venta v
         INNER JOIN Cliente c ON v.dni_cliente = c.dni
         WHERE v.nombre_usuario = @u
         AND v.fecha BETWEEN @d AND @h
         ORDER BY v.fecha ASC;"

            Using da2 As New SqlDataAdapter(sqlVentas, cn)
                da2.SelectCommand.Parameters.AddWithValue("@u", usuario)
                da2.SelectCommand.Parameters.AddWithValue("@d", desde)
                da2.SelectCommand.Parameters.AddWithValue("@h", hasta)
                da2.Fill(dtVentas)
            End Using

            ' === CÁLCULOS PARA LOS LABELS ===

            ' Total de ingresos brutos
            Using cmd As New SqlCommand("
            SELECT ISNULL(SUM(v.total_venta), 0)
            FROM Venta v
            WHERE v.nombre_usuario = @u AND v.fecha BETWEEN @d AND @h;", cn)
                cmd.Parameters.AddWithValue("@u", usuario)
                cmd.Parameters.AddWithValue("@d", desde)
                cmd.Parameters.AddWithValue("@h", hasta)
                ingresosBrutos = Convert.ToDecimal(cmd.ExecuteScalar())
            End Using

            ' Total de ventas realizadas
            Using cmd As New SqlCommand("
            SELECT COUNT(*)
            FROM Venta v
            WHERE v.nombre_usuario = @u AND v.fecha BETWEEN @d AND @h;", cn)
                cmd.Parameters.AddWithValue("@u", usuario)
                cmd.Parameters.AddWithValue("@d", desde)
                cmd.Parameters.AddWithValue("@h", hasta)
                totalVentas = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            ' Total de productos vendidos
            Using cmd As New SqlCommand("
            SELECT ISNULL(SUM(d.cantidad), 0)
            FROM DetalleVenta d
            INNER JOIN Venta v ON d.num_venta = v.num_venta
            WHERE v.nombre_usuario = @u AND v.fecha BETWEEN @d AND @h;", cn)
                cmd.Parameters.AddWithValue("@u", usuario)
                cmd.Parameters.AddWithValue("@d", desde)
                cmd.Parameters.AddWithValue("@h", hasta)
                productosVendidos = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using

        ' === ACTUALIZAR LABELS ===
        LV_INGRESOS.Text = FormatCurrency(ingresosBrutos)
        LV_TOTALVENTAS.Text = totalVentas.ToString()
        LV_PRODVENDIDOS.Text = productosVendidos.ToString()

        ' === CARGAR DATAGRID CON VENTAS ===
        DGVVendedor.DataSource = dtVentas
        DGVVendedor.Columns("fecha").DefaultCellStyle.Format = "dd/MM/yyyy"
        FormatearMonedas(DGVVendedor, {"Monto"})
        Autoajustar(DGVVendedor)

        ' Botón de factura (si no existe)
        If Not DGVVendedor.Columns.Contains("Imprimir") Then
            Dim btnCol As New DataGridViewButtonColumn()
            btnCol.HeaderText = "Factura"
            btnCol.Text = "🧾 Imprimir"
            btnCol.UseColumnTextForButtonValue = True
            btnCol.Name = "Imprimir"
            btnCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            DGVVendedor.Columns.Add(btnCol)
        End If

        ' === GRAFICO DE VENTAS ===
        Try
            CVendedor.Series.Clear()
            CVendedor.ChartAreas.Clear()

            Dim chartArea As New ChartArea("Area1")
            chartArea.AxisX.Title = "Día"
            chartArea.AxisY.Title = "Monto ($)"
            chartArea.AxisX.Interval = 1
            chartArea.AxisX.MajorGrid.Enabled = False
            chartArea.AxisY.MajorGrid.LineColor = Color.LightGray
            CVendedor.ChartAreas.Add(chartArea)

            Dim serie As New Series("Ventas")
            serie.ChartType = SeriesChartType.Column
            serie.Color = Color.ForestGreen
            serie.BorderWidth = 2
            serie.IsValueShownAsLabel = True
            serie.LabelForeColor = Color.DarkGreen
            serie.Font = New System.Drawing.Font("Segoe UI", 8, FontStyle.Bold)

            For Each row As DataRow In dtGrafico.Rows
                Dim dia As String = CDate(row("Día")).ToString("dd/MM")
                Dim monto As Double = Convert.ToDouble(row("Monto"))
                serie.Points.AddXY(dia, monto)
            Next

            CVendedor.Series.Add(serie)
            CVendedor.Titles.Clear()
            CVendedor.Titles.Add("Ventas por Día")
            CVendedor.Titles(0).Font = New System.Drawing.Font("Segoe UI", 11, FontStyle.Bold)
            CVendedor.Titles(0).ForeColor = Color.DarkGreen

        Catch ex As Exception
            MessageBox.Show("Error al generar el gráfico: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------ HELPERS VISUALES ------------------
    Private Sub FormatearMonedas(dgv As DataGridView, cols() As String)
        For Each c In cols
            If dgv.Columns.Contains(c) Then
                dgv.Columns(c).DefaultCellStyle.Format = "C2"
                dgv.Columns(c).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
        Next
    End Sub

    Private Sub Autoajustar(dgv As DataGridView)
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.RowHeadersVisible = False
    End Sub

    Private Sub DGVVendedor_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVVendedor.CellContentClick
        If e.RowIndex >= 0 AndAlso DGVVendedor.Columns(e.ColumnIndex).Name = "Imprimir" Then
            Dim numVenta As Integer = Convert.ToInt32(DGVVendedor.Rows(e.RowIndex).Cells("num_venta").Value)
            GenerarFacturaPDF(numVenta)
        End If
    End Sub



    Private Sub GenerarFacturaPDF(numVenta As Integer)
        Try
            ' --- Consultar datos de la venta ---
            Dim venta As New DataTable()
            Dim detalles As New DataTable()

            Using cn As New SqlConnection(ConnStr)
                cn.Open()

                ' Cabecera (cliente, total, fecha, vendedor)
                Dim sqlVenta As String =
            "SELECT v.num_venta, v.fecha, v.total_venta, 
                    c.nombre AS cliente, c.dni, c.telefono,
                    v.nombre_usuario AS vendedor
             FROM Venta v
             INNER JOIN Cliente c ON v.dni_cliente = c.dni
             WHERE v.num_venta = @num;"
                Using da As New SqlDataAdapter(sqlVenta, cn)
                    da.SelectCommand.Parameters.AddWithValue("@num", numVenta)
                    da.Fill(venta)
                End Using

                ' Detalles de los productos (ahora incluye marca y volumen)
                Dim sqlDetalle As String =
            "SELECT p.nombre AS producto, m.nombre AS marca, p.volumen, 
                    d.cantidad, p.precio, d.subtotal
             FROM DetalleVenta d
             INNER JOIN Producto p ON d.id_producto = p.id_producto
             INNER JOIN Marca m ON p.id_marca = m.id_marca
             WHERE d.num_venta = @num;"
                Using da2 As New SqlDataAdapter(sqlDetalle, cn)
                    da2.SelectCommand.Parameters.AddWithValue("@num", numVenta)
                    da2.Fill(detalles)
                End Using
            End Using

            If venta.Rows.Count = 0 Then
                MessageBox.Show("No se encontró la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim fila = venta.Rows(0)
            Dim rutaArchivo As String = Path.Combine(My.Computer.FileSystem.SpecialDirectories.MyDocuments,
                                                 $"Factura_{numVenta}_{Now:yyyyMMddHHmmss}.pdf")

            ' --- Crear el PDF ---
            Dim doc As New Document(PageSize.A4, 40, 40, 60, 40)
            Dim writer = PdfWriter.GetInstance(doc, New FileStream(rutaArchivo, FileMode.Create))
            doc.Open()

            ' === COLORES Y FUENTES ===
            Dim verde As BaseColor = New BaseColor(34, 139, 34)
            Dim grisClaro As BaseColor = New BaseColor(245, 245, 245)
            Dim grisOscuro As BaseColor = New BaseColor(70, 70, 70)
            Dim fuenteTitulo As iTextSharp.text.Font = FontFactory.GetFont("Helvetica", 18, iTextSharp.text.Font.BOLD, verde)
            Dim fuenteSubtitulo As iTextSharp.text.Font = FontFactory.GetFont("Helvetica", 11, iTextSharp.text.Font.BOLD, grisOscuro)
            Dim fuenteNormal As iTextSharp.text.Font = FontFactory.GetFont("Helvetica", 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK)

            ' === LOGO Y ENCABEZADO ===
            Dim logoPath As String = "C:\Users\santi\OneDrive\Documents\Proyecto\BushmillDrinks\BushmillDrinks\My Project\logo.png"

            Dim tablaEncabezado As New PdfPTable(2)
            tablaEncabezado.WidthPercentage = 100
            tablaEncabezado.SetWidths({20, 80})
            tablaEncabezado.DefaultCell.Border = Rectangle.NO_BORDER

            ' Logo si existe
            If File.Exists(logoPath) Then
                Dim logo = iTextSharp.text.Image.GetInstance(logoPath)
                logo.ScaleAbsolute(60, 60)
                Dim celdaLogo As New PdfPCell(logo)
                celdaLogo.Border = Rectangle.NO_BORDER
                celdaLogo.HorizontalAlignment = Element.ALIGN_LEFT
                celdaLogo.VerticalAlignment = Element.ALIGN_MIDDLE
                tablaEncabezado.AddCell(celdaLogo)
            Else
                ' Si no hay logo, celda vacía
                tablaEncabezado.AddCell(New PdfPCell(New Phrase("")) With {.Border = Rectangle.NO_BORDER})
            End If

            ' Título y subtítulo a la derecha
            Dim textoEncabezado As New Phrase()
            textoEncabezado.Add(New Chunk("Bushmill Drinks" & vbCrLf, fuenteTitulo))
            textoEncabezado.Add(New Chunk($"Factura N° {numVenta}" & vbCrLf, fuenteSubtitulo))

            Dim celdaTexto As New PdfPCell(textoEncabezado)
            celdaTexto.Border = Rectangle.NO_BORDER
            celdaTexto.HorizontalAlignment = Element.ALIGN_RIGHT
            celdaTexto.VerticalAlignment = Element.ALIGN_MIDDLE
            tablaEncabezado.AddCell(celdaTexto)

            doc.Add(tablaEncabezado)

            ' Separador verde debajo del encabezado
            doc.Add(New Paragraph(" "))
            doc.Add(New LineSeparator(0.5F, 100, verde, Element.ALIGN_CENTER, -2))
            doc.Add(New Paragraph(" "))


            ' === DATOS DEL CLIENTE Y VENTA ===
            Dim tablaInfo As New PdfPTable(2)
            tablaInfo.WidthPercentage = 100
            tablaInfo.SetWidths({50, 50})

            tablaInfo.AddCell(New PdfPCell(New Phrase("Cliente", fuenteSubtitulo)) With {.BackgroundColor = grisClaro, .Border = Rectangle.NO_BORDER})
            tablaInfo.AddCell(New PdfPCell(New Phrase("Vendedor", fuenteSubtitulo)) With {.BackgroundColor = grisClaro, .Border = Rectangle.NO_BORDER})

            tablaInfo.AddCell(New Phrase($"{fila("cliente")}" & vbCrLf &
                                    $"DNI: {fila("dni")}" & vbCrLf &
                                    $"Tel: {fila("telefono")}", fuenteNormal))
            tablaInfo.AddCell(New Phrase($"{fila("vendedor")}" & vbCrLf &
                                    $"Fecha: {CDate(fila("fecha")).ToString("dd/MM/yyyy")}", fuenteNormal))
            doc.Add(tablaInfo)
            doc.Add(New Paragraph(" "))
            doc.Add(New LineSeparator(0.5F, 100, BaseColor.GRAY, Element.ALIGN_CENTER, -2))
            doc.Add(New Paragraph(" "))

            ' === DETALLE DE PRODUCTOS ===
            Dim tablaProductos As New PdfPTable(4)
            tablaProductos.WidthPercentage = 100
            tablaProductos.SetWidths({50, 15, 15, 20})
            tablaProductos.SpacingBefore = 10
            tablaProductos.SpacingAfter = 10
            tablaProductos.DefaultCell.Padding = 6

            ' Encabezados
            Dim headers = {"Producto", "Cant.", "Precio", "Subtotal"}
            For Each h In headers
                Dim cell As New PdfPCell(New Phrase(h, fuenteSubtitulo))
                cell.BackgroundColor = verde
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.Padding = 6
                tablaProductos.AddCell(cell)
            Next

            ' Filas de productos con marca + volumen
            Dim alternar As Boolean = False
            For Each dr As DataRow In detalles.Rows
                Dim bg As BaseColor = If(alternar, grisClaro, BaseColor.WHITE)
                alternar = Not alternar

                Dim detalleProd As String = dr("producto").ToString()
                Dim marca As String = If(detalles.Columns.Contains("marca"), dr("marca").ToString(), "")
                Dim volumen As String = If(detalles.Columns.Contains("volumen"), dr("volumen").ToString(), "")

                If Not String.IsNullOrEmpty(marca) Then
                    detalleProd &= " – " & marca
                End If
                If Not String.IsNullOrEmpty(volumen) Then
                    detalleProd &= " (" & volumen & " ml)"
                End If

                tablaProductos.AddCell(New PdfPCell(New Phrase(detalleProd, fuenteNormal)) With {.BackgroundColor = bg})
                tablaProductos.AddCell(New PdfPCell(New Phrase(dr("cantidad").ToString(), fuenteNormal)) With {.HorizontalAlignment = Element.ALIGN_CENTER, .BackgroundColor = bg})
                tablaProductos.AddCell(New PdfPCell(New Phrase(FormatCurrency(dr("precio")), fuenteNormal)) With {.HorizontalAlignment = Element.ALIGN_RIGHT, .BackgroundColor = bg})
                tablaProductos.AddCell(New PdfPCell(New Phrase(FormatCurrency(dr("subtotal")), fuenteNormal)) With {.HorizontalAlignment = Element.ALIGN_RIGHT, .BackgroundColor = bg})
            Next

            doc.Add(tablaProductos)
            doc.Add(New Paragraph(" "))

            ' === TOTAL ===
            Dim tablaTotal As New PdfPTable(1)
            tablaTotal.WidthPercentage = 100
            Dim celdaTotal As New PdfPCell(New Phrase($"TOTAL: {FormatCurrency(fila("total_venta"))}", FontFactory.GetFont("Helvetica", 14, Font.Bold, verde)))
            celdaTotal.HorizontalAlignment = Element.ALIGN_RIGHT
            celdaTotal.Border = Rectangle.NO_BORDER
            celdaTotal.Padding = 5
            tablaTotal.AddCell(celdaTotal)
            doc.Add(tablaTotal)

            doc.Add(New Paragraph(" "))
            doc.Add(New LineSeparator(0.5F, 100, verde, Element.ALIGN_CENTER, -2))
            doc.Add(New Paragraph(" "))

            ' === PIE ===
            Dim pie As New Paragraph("Gracias por su compra. ¡Lo esperamos pronto!", FontFactory.GetFont("Helvetica", 10, Font.Italic, BaseColor.DARK_GRAY))
            pie.Alignment = Element.ALIGN_CENTER
            doc.Add(pie)

            doc.Close()
            writer.Close()

            Process.Start(New ProcessStartInfo With {.FileName = rutaArchivo, .UseShellExecute = True})

        Catch ex As Exception
            MessageBox.Show($"Error al generar factura: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarVendedores()
        CBVendedores.Items.Clear()

        Using cn As New SqlConnection(ConnStr)
            cn.Open()
            Dim cmd As New SqlCommand("SELECT DISTINCT nombre_usuario FROM Venta ORDER BY nombre_usuario;", cn)
            Dim rd As SqlDataReader = cmd.ExecuteReader()

            While rd.Read()
                CBVendedores.Items.Add(rd("nombre_usuario").ToString())
            End While
            rd.Close()
        End Using

        If CBVendedores.Items.Count > 0 Then
            CBVendedores.SelectedIndex = 0
        End If
    End Sub

    Private Sub CBVendedores_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CBVendedores.SelectedIndexChanged
        If SessionUser.Rol.ToLower() = "gerente" Then
            CargarReportes()
        End If
    End Sub

End Class

