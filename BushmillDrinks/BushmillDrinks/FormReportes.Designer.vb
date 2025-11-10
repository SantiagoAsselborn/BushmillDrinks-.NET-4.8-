<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormReportes
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea3 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend3 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim ChartArea4 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend4 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.BActualizar = New System.Windows.Forms.Button()
        Me.LFiltrar = New System.Windows.Forms.Label()
        Me.DPDesde = New System.Windows.Forms.DateTimePicker()
        Me.DPHasta = New System.Windows.Forms.DateTimePicker()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.TC = New System.Windows.Forms.TabControl()
        Me.TPGerencia = New System.Windows.Forms.TabPage()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel12 = New System.Windows.Forms.TableLayoutPanel()
        Me.CGerencia1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.CGerencia2 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel8 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel9 = New System.Windows.Forms.TableLayoutPanel()
        Me.L_TOPVEND = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel10 = New System.Windows.Forms.TableLayoutPanel()
        Me.L_TOTALSTOCK = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel11 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.L_TOTALGAN = New System.Windows.Forms.Label()
        Me.DGVGerencia = New System.Windows.Forms.DataGridView()
        Me.TPAdmin = New System.Windows.Forms.TabPage()
        Me.CAdmin = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.TableLayoutPanel5 = New System.Windows.Forms.TableLayoutPanel()
        Me.L_NOMBRETOP = New System.Windows.Forms.Label()
        Me.LBebidaTop = New System.Windows.Forms.Label()
        Me.TableLayoutPanel6 = New System.Windows.Forms.TableLayoutPanel()
        Me.L_STOCKTOTAL = New System.Windows.Forms.Label()
        Me.LStockTotal = New System.Windows.Forms.Label()
        Me.TableLayoutPanel7 = New System.Windows.Forms.TableLayoutPanel()
        Me.LSinStock = New System.Windows.Forms.Label()
        Me.L_SINSTOCK = New System.Windows.Forms.Label()
        Me.DGVAdmin = New System.Windows.Forms.DataGridView()
        Me.TPVendedor = New System.Windows.Forms.TabPage()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.CVendedor = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.TLP_PRODVENDIDOS = New System.Windows.Forms.TableLayoutPanel()
        Me.LV_PRODVENDIDOS = New System.Windows.Forms.Label()
        Me.LT_ProdVendidos = New System.Windows.Forms.Label()
        Me.TLP_TOTALVENTAS = New System.Windows.Forms.TableLayoutPanel()
        Me.LV_TOTALVENTAS = New System.Windows.Forms.Label()
        Me.LT_TotalVentas = New System.Windows.Forms.Label()
        Me.CBVendedores = New System.Windows.Forms.ComboBox()
        Me.TLP_Ingresos = New System.Windows.Forms.TableLayoutPanel()
        Me.LT_Ingresos = New System.Windows.Forms.Label()
        Me.LV_INGRESOS = New System.Windows.Forms.Label()
        Me.DGVVendedor = New System.Windows.Forms.DataGridView()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.TC.SuspendLayout()
        Me.TPGerencia.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.TableLayoutPanel12.SuspendLayout()
        CType(Me.CGerencia1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CGerencia2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.TableLayoutPanel8.SuspendLayout()
        Me.TableLayoutPanel9.SuspendLayout()
        Me.TableLayoutPanel10.SuspendLayout()
        Me.TableLayoutPanel11.SuspendLayout()
        CType(Me.DGVGerencia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TPAdmin.SuspendLayout()
        CType(Me.CAdmin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel6.SuspendLayout()
        Me.TableLayoutPanel4.SuspendLayout()
        Me.TableLayoutPanel5.SuspendLayout()
        Me.TableLayoutPanel6.SuspendLayout()
        Me.TableLayoutPanel7.SuspendLayout()
        CType(Me.DGVAdmin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TPVendedor.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.CVendedor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.TLP_PRODVENDIDOS.SuspendLayout()
        Me.TLP_TOTALVENTAS.SuspendLayout()
        Me.TLP_Ingresos.SuspendLayout()
        CType(Me.DGVVendedor, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(800, 60)
        Me.Panel1.TabIndex = 0
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.LightGray
        Me.TableLayoutPanel1.ColumnCount = 4
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.BActualizar, 3, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LFiltrar, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.DPDesde, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.DPHasta, 2, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(798, 58)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'BActualizar
        '
        Me.BActualizar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BActualizar.Location = New System.Drawing.Point(650, 17)
        Me.BActualizar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BActualizar.Name = "BActualizar"
        Me.BActualizar.Size = New System.Drawing.Size(94, 23)
        Me.BActualizar.TabIndex = 0
        Me.BActualizar.Text = "Actualizar"
        Me.BActualizar.UseVisualStyleBackColor = True
        '
        'LFiltrar
        '
        Me.LFiltrar.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LFiltrar.AutoSize = True
        Me.LFiltrar.Location = New System.Drawing.Point(111, 21)
        Me.LFiltrar.Name = "LFiltrar"
        Me.LFiltrar.Size = New System.Drawing.Size(85, 16)
        Me.LFiltrar.TabIndex = 2
        Me.LFiltrar.Text = "Filtrar desde:"
        '
        'DPDesde
        '
        Me.DPDesde.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.DPDesde.Location = New System.Drawing.Point(202, 18)
        Me.DPDesde.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DPDesde.Name = "DPDesde"
        Me.DPDesde.Size = New System.Drawing.Size(193, 22)
        Me.DPDesde.TabIndex = 7
        '
        'DPHasta
        '
        Me.DPHasta.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.DPHasta.Location = New System.Drawing.Point(401, 18)
        Me.DPHasta.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DPHasta.Name = "DPHasta"
        Me.DPHasta.Size = New System.Drawing.Size(193, 22)
        Me.DPHasta.TabIndex = 8
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightGray
        Me.Panel3.Controls.Add(Me.TableLayoutPanel2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(800, 8)
        Me.Panel3.TabIndex = 10
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 1
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(731, 36)
        Me.TableLayoutPanel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 1
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(800, 100)
        Me.TableLayoutPanel2.TabIndex = 10
        '
        'TC
        '
        Me.TC.Controls.Add(Me.TPGerencia)
        Me.TC.Controls.Add(Me.TPAdmin)
        Me.TC.Controls.Add(Me.TPVendedor)
        Me.TC.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TC.Location = New System.Drawing.Point(0, 8)
        Me.TC.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TC.Name = "TC"
        Me.TC.SelectedIndex = 0
        Me.TC.Size = New System.Drawing.Size(800, 292)
        Me.TC.TabIndex = 0
        '
        'TPGerencia
        '
        Me.TPGerencia.Controls.Add(Me.Panel8)
        Me.TPGerencia.Controls.Add(Me.Panel7)
        Me.TPGerencia.Controls.Add(Me.DGVGerencia)
        Me.TPGerencia.Location = New System.Drawing.Point(4, 25)
        Me.TPGerencia.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPGerencia.Name = "TPGerencia"
        Me.TPGerencia.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPGerencia.Size = New System.Drawing.Size(792, 263)
        Me.TPGerencia.TabIndex = 0
        Me.TPGerencia.Text = "Gerencia"
        Me.TPGerencia.UseVisualStyleBackColor = True
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.TableLayoutPanel12)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(3, 102)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(786, 159)
        Me.Panel8.TabIndex = 2
        '
        'TableLayoutPanel12
        '
        Me.TableLayoutPanel12.ColumnCount = 2
        Me.TableLayoutPanel12.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel12.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel12.Controls.Add(Me.CGerencia1, 0, 0)
        Me.TableLayoutPanel12.Controls.Add(Me.CGerencia2, 1, 0)
        Me.TableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel12.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel12.Name = "TableLayoutPanel12"
        Me.TableLayoutPanel12.RowCount = 1
        Me.TableLayoutPanel12.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel12.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel12.Size = New System.Drawing.Size(786, 159)
        Me.TableLayoutPanel12.TabIndex = 0
        '
        'CGerencia1
        '
        ChartArea1.Name = "ChartArea1"
        Me.CGerencia1.ChartAreas.Add(ChartArea1)
        Me.CGerencia1.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Name = "Legend1"
        Me.CGerencia1.Legends.Add(Legend1)
        Me.CGerencia1.Location = New System.Drawing.Point(3, 3)
        Me.CGerencia1.Name = "CGerencia1"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Series1.YValuesPerPoint = 4
        Me.CGerencia1.Series.Add(Series1)
        Me.CGerencia1.Size = New System.Drawing.Size(387, 153)
        Me.CGerencia1.TabIndex = 0
        '
        'CGerencia2
        '
        ChartArea2.Name = "ChartArea1"
        Me.CGerencia2.ChartAreas.Add(ChartArea2)
        Me.CGerencia2.Dock = System.Windows.Forms.DockStyle.Fill
        Legend2.Name = "Legend1"
        Me.CGerencia2.Legends.Add(Legend2)
        Me.CGerencia2.Location = New System.Drawing.Point(396, 3)
        Me.CGerencia2.Name = "CGerencia2"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Range
        Series2.Legend = "Legend1"
        Series2.Name = "Series1"
        Series2.YValuesPerPoint = 2
        Me.CGerencia2.Series.Add(Series2)
        Me.CGerencia2.Size = New System.Drawing.Size(387, 153)
        Me.CGerencia2.TabIndex = 1
        Me.CGerencia2.Text = "Chart1"
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.LightGray
        Me.Panel7.Controls.Add(Me.TableLayoutPanel8)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(3, 2)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(786, 100)
        Me.Panel7.TabIndex = 1
        '
        'TableLayoutPanel8
        '
        Me.TableLayoutPanel8.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel8.ColumnCount = 3
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel8.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel8.Controls.Add(Me.TableLayoutPanel9, 2, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.TableLayoutPanel10, 1, 0)
        Me.TableLayoutPanel8.Controls.Add(Me.TableLayoutPanel11, 0, 0)
        Me.TableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel8.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel8.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel8.Name = "TableLayoutPanel8"
        Me.TableLayoutPanel8.RowCount = 1
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel8.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99.0!))
        Me.TableLayoutPanel8.Size = New System.Drawing.Size(786, 100)
        Me.TableLayoutPanel8.TabIndex = 2
        '
        'TableLayoutPanel9
        '
        Me.TableLayoutPanel9.ColumnCount = 1
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.Controls.Add(Me.L_TOPVEND, 0, 1)
        Me.TableLayoutPanel9.Controls.Add(Me.Label2, 0, 0)
        Me.TableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel9.Location = New System.Drawing.Point(526, 3)
        Me.TableLayoutPanel9.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel9.Name = "TableLayoutPanel9"
        Me.TableLayoutPanel9.RowCount = 2
        Me.TableLayoutPanel9.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel9.Size = New System.Drawing.Size(256, 94)
        Me.TableLayoutPanel9.TabIndex = 2
        '
        'L_TOPVEND
        '
        Me.L_TOPVEND.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_TOPVEND.AutoSize = True
        Me.L_TOPVEND.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_TOPVEND.ForeColor = System.Drawing.SystemColors.ControlText
        Me.L_TOPVEND.Location = New System.Drawing.Point(128, 55)
        Me.L_TOPVEND.Name = "L_TOPVEND"
        Me.L_TOPVEND.Size = New System.Drawing.Size(0, 30)
        Me.L_TOPVEND.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.Location = New System.Drawing.Point(11, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(234, 32)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "MEJOR VENDEDOR"
        '
        'TableLayoutPanel10
        '
        Me.TableLayoutPanel10.ColumnCount = 1
        Me.TableLayoutPanel10.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel10.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel10.Controls.Add(Me.L_TOTALSTOCK, 0, 1)
        Me.TableLayoutPanel10.Controls.Add(Me.Label4, 0, 0)
        Me.TableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel10.Location = New System.Drawing.Point(265, 3)
        Me.TableLayoutPanel10.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel10.Name = "TableLayoutPanel10"
        Me.TableLayoutPanel10.RowCount = 2
        Me.TableLayoutPanel10.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel10.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel10.Size = New System.Drawing.Size(254, 94)
        Me.TableLayoutPanel10.TabIndex = 1
        '
        'L_TOTALSTOCK
        '
        Me.L_TOTALSTOCK.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_TOTALSTOCK.AutoSize = True
        Me.L_TOTALSTOCK.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_TOTALSTOCK.ForeColor = System.Drawing.SystemColors.ControlText
        Me.L_TOTALSTOCK.Location = New System.Drawing.Point(127, 55)
        Me.L_TOTALSTOCK.Name = "L_TOTALSTOCK"
        Me.L_TOTALSTOCK.Size = New System.Drawing.Size(0, 30)
        Me.L_TOTALSTOCK.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.Location = New System.Drawing.Point(43, 7)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(167, 32)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "STOCK TOTAL"
        '
        'TableLayoutPanel11
        '
        Me.TableLayoutPanel11.ColumnCount = 1
        Me.TableLayoutPanel11.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel11.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel11.Controls.Add(Me.Label5, 0, 0)
        Me.TableLayoutPanel11.Controls.Add(Me.L_TOTALGAN, 0, 1)
        Me.TableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel11.Location = New System.Drawing.Point(4, 3)
        Me.TableLayoutPanel11.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel11.Name = "TableLayoutPanel11"
        Me.TableLayoutPanel11.RowCount = 2
        Me.TableLayoutPanel11.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel11.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel11.Size = New System.Drawing.Size(254, 94)
        Me.TableLayoutPanel11.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(45, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(163, 47)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "GANANCIAS TOTALES"
        '
        'L_TOTALGAN
        '
        Me.L_TOTALGAN.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_TOTALGAN.AutoSize = True
        Me.L_TOTALGAN.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_TOTALGAN.ForeColor = System.Drawing.Color.DarkGreen
        Me.L_TOTALGAN.Location = New System.Drawing.Point(114, 55)
        Me.L_TOTALGAN.Name = "L_TOTALGAN"
        Me.L_TOTALGAN.Size = New System.Drawing.Size(26, 30)
        Me.L_TOTALGAN.TabIndex = 1
        Me.L_TOTALGAN.Text = "$"
        '
        'DGVGerencia
        '
        Me.DGVGerencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVGerencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DGVGerencia.Location = New System.Drawing.Point(3, 2)
        Me.DGVGerencia.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DGVGerencia.Name = "DGVGerencia"
        Me.DGVGerencia.RowHeadersWidth = 51
        Me.DGVGerencia.Size = New System.Drawing.Size(786, 259)
        Me.DGVGerencia.TabIndex = 0
        '
        'TPAdmin
        '
        Me.TPAdmin.Controls.Add(Me.CAdmin)
        Me.TPAdmin.Controls.Add(Me.Panel6)
        Me.TPAdmin.Controls.Add(Me.DGVAdmin)
        Me.TPAdmin.Location = New System.Drawing.Point(4, 25)
        Me.TPAdmin.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPAdmin.Name = "TPAdmin"
        Me.TPAdmin.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPAdmin.Size = New System.Drawing.Size(792, 263)
        Me.TPAdmin.TabIndex = 1
        Me.TPAdmin.Text = "Administracion"
        Me.TPAdmin.UseVisualStyleBackColor = True
        '
        'CAdmin
        '
        ChartArea3.Name = "ChartArea1"
        Me.CAdmin.ChartAreas.Add(ChartArea3)
        Me.CAdmin.Dock = System.Windows.Forms.DockStyle.Fill
        Legend3.Name = "Legend1"
        Me.CAdmin.Legends.Add(Legend3)
        Me.CAdmin.Location = New System.Drawing.Point(3, 102)
        Me.CAdmin.Name = "CAdmin"
        Series3.ChartArea = "ChartArea1"
        Series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pyramid
        Series3.Legend = "Legend1"
        Series3.Name = "Series4"
        Series3.YValuesPerPoint = 2
        Me.CAdmin.Series.Add(Series3)
        Me.CAdmin.Size = New System.Drawing.Size(786, 86)
        Me.CAdmin.TabIndex = 2
        Me.CAdmin.Text = "CAdmin"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.LightGray
        Me.Panel6.Controls.Add(Me.TableLayoutPanel4)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(3, 2)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(786, 100)
        Me.Panel6.TabIndex = 1
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel4.ColumnCount = 3
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel4.Controls.Add(Me.TableLayoutPanel5, 2, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.TableLayoutPanel6, 1, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.TableLayoutPanel7, 0, 0)
        Me.TableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99.0!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(786, 100)
        Me.TableLayoutPanel4.TabIndex = 1
        '
        'TableLayoutPanel5
        '
        Me.TableLayoutPanel5.ColumnCount = 1
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.Controls.Add(Me.L_NOMBRETOP, 0, 1)
        Me.TableLayoutPanel5.Controls.Add(Me.LBebidaTop, 0, 0)
        Me.TableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel5.Location = New System.Drawing.Point(526, 3)
        Me.TableLayoutPanel5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel5.Name = "TableLayoutPanel5"
        Me.TableLayoutPanel5.RowCount = 2
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel5.Size = New System.Drawing.Size(256, 94)
        Me.TableLayoutPanel5.TabIndex = 2
        '
        'L_NOMBRETOP
        '
        Me.L_NOMBRETOP.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_NOMBRETOP.AutoSize = True
        Me.L_NOMBRETOP.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_NOMBRETOP.ForeColor = System.Drawing.SystemColors.ControlText
        Me.L_NOMBRETOP.Location = New System.Drawing.Point(128, 55)
        Me.L_NOMBRETOP.Name = "L_NOMBRETOP"
        Me.L_NOMBRETOP.Size = New System.Drawing.Size(0, 30)
        Me.L_NOMBRETOP.TabIndex = 3
        '
        'LBebidaTop
        '
        Me.LBebidaTop.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LBebidaTop.AutoSize = True
        Me.LBebidaTop.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LBebidaTop.Location = New System.Drawing.Point(51, 7)
        Me.LBebidaTop.Name = "LBebidaTop"
        Me.LBebidaTop.Size = New System.Drawing.Size(153, 32)
        Me.LBebidaTop.TabIndex = 1
        Me.LBebidaTop.Text = "BEBIDA TOP"
        '
        'TableLayoutPanel6
        '
        Me.TableLayoutPanel6.ColumnCount = 1
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.Controls.Add(Me.L_STOCKTOTAL, 0, 1)
        Me.TableLayoutPanel6.Controls.Add(Me.LStockTotal, 0, 0)
        Me.TableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel6.Location = New System.Drawing.Point(265, 3)
        Me.TableLayoutPanel6.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel6.Name = "TableLayoutPanel6"
        Me.TableLayoutPanel6.RowCount = 2
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel6.Size = New System.Drawing.Size(254, 94)
        Me.TableLayoutPanel6.TabIndex = 1
        '
        'L_STOCKTOTAL
        '
        Me.L_STOCKTOTAL.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_STOCKTOTAL.AutoSize = True
        Me.L_STOCKTOTAL.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_STOCKTOTAL.ForeColor = System.Drawing.SystemColors.ControlText
        Me.L_STOCKTOTAL.Location = New System.Drawing.Point(127, 55)
        Me.L_STOCKTOTAL.Name = "L_STOCKTOTAL"
        Me.L_STOCKTOTAL.Size = New System.Drawing.Size(0, 30)
        Me.L_STOCKTOTAL.TabIndex = 2
        '
        'LStockTotal
        '
        Me.LStockTotal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LStockTotal.AutoSize = True
        Me.LStockTotal.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LStockTotal.Location = New System.Drawing.Point(43, 7)
        Me.LStockTotal.Name = "LStockTotal"
        Me.LStockTotal.Size = New System.Drawing.Size(167, 32)
        Me.LStockTotal.TabIndex = 1
        Me.LStockTotal.Text = "STOCK TOTAL"
        '
        'TableLayoutPanel7
        '
        Me.TableLayoutPanel7.ColumnCount = 1
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel7.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel7.Controls.Add(Me.LSinStock, 0, 0)
        Me.TableLayoutPanel7.Controls.Add(Me.L_SINSTOCK, 0, 1)
        Me.TableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel7.Location = New System.Drawing.Point(4, 3)
        Me.TableLayoutPanel7.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel7.Name = "TableLayoutPanel7"
        Me.TableLayoutPanel7.RowCount = 2
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel7.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel7.Size = New System.Drawing.Size(254, 94)
        Me.TableLayoutPanel7.TabIndex = 0
        '
        'LSinStock
        '
        Me.LSinStock.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LSinStock.AutoSize = True
        Me.LSinStock.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LSinStock.Location = New System.Drawing.Point(6, 7)
        Me.LSinStock.Name = "LSinStock"
        Me.LSinStock.Size = New System.Drawing.Size(242, 32)
        Me.LSinStock.TabIndex = 0
        Me.LSinStock.Text = "BEBIDAS SIN STOCK"
        '
        'L_SINSTOCK
        '
        Me.L_SINSTOCK.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.L_SINSTOCK.AutoSize = True
        Me.L_SINSTOCK.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.L_SINSTOCK.ForeColor = System.Drawing.Color.Red
        Me.L_SINSTOCK.Location = New System.Drawing.Point(127, 55)
        Me.L_SINSTOCK.Name = "L_SINSTOCK"
        Me.L_SINSTOCK.Size = New System.Drawing.Size(0, 30)
        Me.L_SINSTOCK.TabIndex = 1
        '
        'DGVAdmin
        '
        Me.DGVAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVAdmin.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DGVAdmin.Location = New System.Drawing.Point(3, 188)
        Me.DGVAdmin.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DGVAdmin.Name = "DGVAdmin"
        Me.DGVAdmin.RowHeadersWidth = 51
        Me.DGVAdmin.Size = New System.Drawing.Size(786, 73)
        Me.DGVAdmin.TabIndex = 0
        '
        'TPVendedor
        '
        Me.TPVendedor.Controls.Add(Me.Panel5)
        Me.TPVendedor.Controls.Add(Me.Panel4)
        Me.TPVendedor.Controls.Add(Me.DGVVendedor)
        Me.TPVendedor.Location = New System.Drawing.Point(4, 25)
        Me.TPVendedor.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPVendedor.Name = "TPVendedor"
        Me.TPVendedor.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TPVendedor.Size = New System.Drawing.Size(792, 263)
        Me.TPVendedor.TabIndex = 2
        Me.TPVendedor.Text = "Vendedor"
        Me.TPVendedor.UseVisualStyleBackColor = True
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.CVendedor)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(3, 102)
        Me.Panel5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(786, 85)
        Me.Panel5.TabIndex = 2
        '
        'CVendedor
        '
        ChartArea4.Name = "ChartArea1"
        Me.CVendedor.ChartAreas.Add(ChartArea4)
        Me.CVendedor.Dock = System.Windows.Forms.DockStyle.Fill
        Legend4.Name = "Legend1"
        Me.CVendedor.Legends.Add(Legend4)
        Me.CVendedor.Location = New System.Drawing.Point(0, 0)
        Me.CVendedor.Name = "CVendedor"
        Series4.ChartArea = "ChartArea1"
        Series4.Legend = "Legend1"
        Series4.Name = "Series1"
        Me.CVendedor.Series.Add(Series4)
        Me.CVendedor.Size = New System.Drawing.Size(786, 85)
        Me.CVendedor.TabIndex = 0
        Me.CVendedor.Text = "Chart1"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.LightGray
        Me.Panel4.Controls.Add(Me.TableLayoutPanel3)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(3, 2)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(786, 100)
        Me.Panel4.TabIndex = 1
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel3.ColumnCount = 3
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel3.Controls.Add(Me.TLP_PRODVENDIDOS, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.TLP_TOTALVENTAS, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.TLP_Ingresos, 0, 0)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(786, 100)
        Me.TableLayoutPanel3.TabIndex = 0
        '
        'TLP_PRODVENDIDOS
        '
        Me.TLP_PRODVENDIDOS.ColumnCount = 1
        Me.TLP_PRODVENDIDOS.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_PRODVENDIDOS.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_PRODVENDIDOS.Controls.Add(Me.LV_PRODVENDIDOS, 0, 1)
        Me.TLP_PRODVENDIDOS.Controls.Add(Me.LT_ProdVendidos, 0, 0)
        Me.TLP_PRODVENDIDOS.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TLP_PRODVENDIDOS.Location = New System.Drawing.Point(526, 3)
        Me.TLP_PRODVENDIDOS.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TLP_PRODVENDIDOS.Name = "TLP_PRODVENDIDOS"
        Me.TLP_PRODVENDIDOS.RowCount = 2
        Me.TLP_PRODVENDIDOS.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_PRODVENDIDOS.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_PRODVENDIDOS.Size = New System.Drawing.Size(256, 94)
        Me.TLP_PRODVENDIDOS.TabIndex = 2
        '
        'LV_PRODVENDIDOS
        '
        Me.LV_PRODVENDIDOS.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LV_PRODVENDIDOS.AutoSize = True
        Me.LV_PRODVENDIDOS.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.LV_PRODVENDIDOS.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LV_PRODVENDIDOS.Location = New System.Drawing.Point(128, 55)
        Me.LV_PRODVENDIDOS.Name = "LV_PRODVENDIDOS"
        Me.LV_PRODVENDIDOS.Size = New System.Drawing.Size(0, 30)
        Me.LV_PRODVENDIDOS.TabIndex = 3
        '
        'LT_ProdVendidos
        '
        Me.LT_ProdVendidos.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LT_ProdVendidos.AutoSize = True
        Me.LT_ProdVendidos.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LT_ProdVendidos.Location = New System.Drawing.Point(46, 0)
        Me.LT_ProdVendidos.Name = "LT_ProdVendidos"
        Me.LT_ProdVendidos.Size = New System.Drawing.Size(164, 47)
        Me.LT_ProdVendidos.TabIndex = 1
        Me.LT_ProdVendidos.Text = "PRODUCTOS VENDIDOS"
        '
        'TLP_TOTALVENTAS
        '
        Me.TLP_TOTALVENTAS.ColumnCount = 1
        Me.TLP_TOTALVENTAS.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TLP_TOTALVENTAS.Controls.Add(Me.LV_TOTALVENTAS, 0, 2)
        Me.TLP_TOTALVENTAS.Controls.Add(Me.LT_TotalVentas, 0, 1)
        Me.TLP_TOTALVENTAS.Controls.Add(Me.CBVendedores, 0, 0)
        Me.TLP_TOTALVENTAS.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TLP_TOTALVENTAS.Location = New System.Drawing.Point(265, 3)
        Me.TLP_TOTALVENTAS.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TLP_TOTALVENTAS.Name = "TLP_TOTALVENTAS"
        Me.TLP_TOTALVENTAS.RowCount = 3
        Me.TLP_TOTALVENTAS.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TLP_TOTALVENTAS.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TLP_TOTALVENTAS.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.TLP_TOTALVENTAS.Size = New System.Drawing.Size(254, 94)
        Me.TLP_TOTALVENTAS.TabIndex = 1
        '
        'LV_TOTALVENTAS
        '
        Me.LV_TOTALVENTAS.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LV_TOTALVENTAS.AutoSize = True
        Me.LV_TOTALVENTAS.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.LV_TOTALVENTAS.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LV_TOTALVENTAS.Location = New System.Drawing.Point(127, 59)
        Me.LV_TOTALVENTAS.Name = "LV_TOTALVENTAS"
        Me.LV_TOTALVENTAS.Size = New System.Drawing.Size(0, 30)
        Me.LV_TOTALVENTAS.TabIndex = 2
        '
        'LT_TotalVentas
        '
        Me.LT_TotalVentas.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LT_TotalVentas.AutoSize = True
        Me.LT_TotalVentas.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LT_TotalVentas.Location = New System.Drawing.Point(17, 20)
        Me.LT_TotalVentas.Name = "LT_TotalVentas"
        Me.LT_TotalVentas.Size = New System.Drawing.Size(220, 32)
        Me.LT_TotalVentas.TabIndex = 1
        Me.LT_TotalVentas.Text = "TOTAL DE VENTAS"
        '
        'CBVendedores
        '
        Me.CBVendedores.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CBVendedores.FormattingEnabled = True
        Me.CBVendedores.Location = New System.Drawing.Point(66, 3)
        Me.CBVendedores.Name = "CBVendedores"
        Me.CBVendedores.Size = New System.Drawing.Size(121, 24)
        Me.CBVendedores.TabIndex = 3
        '
        'TLP_Ingresos
        '
        Me.TLP_Ingresos.ColumnCount = 1
        Me.TLP_Ingresos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_Ingresos.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_Ingresos.Controls.Add(Me.LT_Ingresos, 0, 0)
        Me.TLP_Ingresos.Controls.Add(Me.LV_INGRESOS, 0, 1)
        Me.TLP_Ingresos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TLP_Ingresos.Location = New System.Drawing.Point(4, 3)
        Me.TLP_Ingresos.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TLP_Ingresos.Name = "TLP_Ingresos"
        Me.TLP_Ingresos.RowCount = 2
        Me.TLP_Ingresos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_Ingresos.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TLP_Ingresos.Size = New System.Drawing.Size(254, 94)
        Me.TLP_Ingresos.TabIndex = 0
        '
        'LT_Ingresos
        '
        Me.LT_Ingresos.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LT_Ingresos.AutoSize = True
        Me.LT_Ingresos.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.LT_Ingresos.Location = New System.Drawing.Point(12, 7)
        Me.LT_Ingresos.Name = "LT_Ingresos"
        Me.LT_Ingresos.Size = New System.Drawing.Size(230, 32)
        Me.LT_Ingresos.TabIndex = 0
        Me.LT_Ingresos.Text = "INGRESOS BRUTOS"
        '
        'LV_INGRESOS
        '
        Me.LV_INGRESOS.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LV_INGRESOS.AutoSize = True
        Me.LV_INGRESOS.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.LV_INGRESOS.ForeColor = System.Drawing.Color.DarkGreen
        Me.LV_INGRESOS.Location = New System.Drawing.Point(114, 55)
        Me.LV_INGRESOS.Name = "LV_INGRESOS"
        Me.LV_INGRESOS.Size = New System.Drawing.Size(26, 30)
        Me.LV_INGRESOS.TabIndex = 1
        Me.LV_INGRESOS.Text = "$"
        '
        'DGVVendedor
        '
        Me.DGVVendedor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVVendedor.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DGVVendedor.Location = New System.Drawing.Point(3, 187)
        Me.DGVVendedor.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DGVVendedor.Name = "DGVVendedor"
        Me.DGVVendedor.RowHeadersWidth = 51
        Me.DGVVendedor.Size = New System.Drawing.Size(786, 74)
        Me.DGVVendedor.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ControlDark
        Me.Panel2.Controls.Add(Me.TC)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 60)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(800, 300)
        Me.Panel2.TabIndex = 1
        '
        'FormReportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 360)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FormReportes"
        Me.Text = "FormReportes"
        Me.Panel1.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.TC.ResumeLayout(False)
        Me.TPGerencia.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.TableLayoutPanel12.ResumeLayout(False)
        CType(Me.CGerencia1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CGerencia2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.TableLayoutPanel8.ResumeLayout(False)
        Me.TableLayoutPanel9.ResumeLayout(False)
        Me.TableLayoutPanel9.PerformLayout()
        Me.TableLayoutPanel10.ResumeLayout(False)
        Me.TableLayoutPanel10.PerformLayout()
        Me.TableLayoutPanel11.ResumeLayout(False)
        Me.TableLayoutPanel11.PerformLayout()
        CType(Me.DGVGerencia, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TPAdmin.ResumeLayout(False)
        CType(Me.CAdmin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel6.ResumeLayout(False)
        Me.TableLayoutPanel4.ResumeLayout(False)
        Me.TableLayoutPanel5.ResumeLayout(False)
        Me.TableLayoutPanel5.PerformLayout()
        Me.TableLayoutPanel6.ResumeLayout(False)
        Me.TableLayoutPanel6.PerformLayout()
        Me.TableLayoutPanel7.ResumeLayout(False)
        Me.TableLayoutPanel7.PerformLayout()
        CType(Me.DGVAdmin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TPVendedor.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        CType(Me.CVendedor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TLP_PRODVENDIDOS.ResumeLayout(False)
        Me.TLP_PRODVENDIDOS.PerformLayout()
        Me.TLP_TOTALVENTAS.ResumeLayout(False)
        Me.TLP_TOTALVENTAS.PerformLayout()
        Me.TLP_Ingresos.ResumeLayout(False)
        Me.TLP_Ingresos.PerformLayout()
        CType(Me.DGVVendedor, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents BActualizar As Button
    Friend WithEvents LFiltrar As Label
    Friend WithEvents DPDesde As DateTimePicker
    Friend WithEvents DPHasta As DateTimePicker
    Friend WithEvents Panel3 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents TC As TabControl
    Friend WithEvents TPGerencia As TabPage
    Friend WithEvents DGVGerencia As DataGridView
    Friend WithEvents TPAdmin As TabPage
    Friend WithEvents DGVAdmin As DataGridView
    Friend WithEvents TPVendedor As TabPage
    Friend WithEvents DGVVendedor As DataGridView
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents TLP_PRODVENDIDOS As TableLayoutPanel
    Friend WithEvents TLP_TOTALVENTAS As TableLayoutPanel
    Friend WithEvents TLP_Ingresos As TableLayoutPanel
    Friend WithEvents LT_Ingresos As Label
    Friend WithEvents LT_TotalVentas As Label
    Friend WithEvents LT_ProdVendidos As Label
    Friend WithEvents LV_INGRESOS As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents LV_PRODVENDIDOS As Label
    Friend WithEvents LV_TOTALVENTAS As Label
    Friend WithEvents CVendedor As DataVisualization.Charting.Chart
    Friend WithEvents Panel6 As Panel
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel5 As TableLayoutPanel
    Friend WithEvents L_NOMBRETOP As Label
    Friend WithEvents LBebidaTop As Label
    Friend WithEvents TableLayoutPanel6 As TableLayoutPanel
    Friend WithEvents L_STOCKTOTAL As Label
    Friend WithEvents LStockTotal As Label
    Friend WithEvents TableLayoutPanel7 As TableLayoutPanel
    Friend WithEvents LSinStock As Label
    Friend WithEvents L_SINSTOCK As Label
    Friend WithEvents CAdmin As DataVisualization.Charting.Chart
    Friend WithEvents Panel7 As Panel
    Friend WithEvents TableLayoutPanel8 As TableLayoutPanel
    Friend WithEvents TableLayoutPanel9 As TableLayoutPanel
    Friend WithEvents L_TOPVEND As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TableLayoutPanel10 As TableLayoutPanel
    Friend WithEvents L_TOTALSTOCK As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TableLayoutPanel11 As TableLayoutPanel
    Friend WithEvents Label5 As Label
    Friend WithEvents L_TOTALGAN As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents TableLayoutPanel12 As TableLayoutPanel
    Friend WithEvents CGerencia1 As DataVisualization.Charting.Chart
    Friend WithEvents CGerencia2 As DataVisualization.Charting.Chart
    Friend WithEvents CBVendedores As ComboBox
End Class
