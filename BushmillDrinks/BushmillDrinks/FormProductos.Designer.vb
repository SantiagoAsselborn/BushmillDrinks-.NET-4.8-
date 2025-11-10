<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormProductos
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
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.DGVProductos = New System.Windows.Forms.DataGridView()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.BSuspender = New System.Windows.Forms.Button()
        Me.BAgregar = New System.Windows.Forms.Button()
        Me.BEditar = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.TBNombre = New System.Windows.Forms.TextBox()
        Me.LNombre = New System.Windows.Forms.Label()
        Me.LCodigoBarra = New System.Windows.Forms.Label()
        Me.TBCodBarra = New System.Windows.Forms.TextBox()
        Me.CBCategoria = New System.Windows.Forms.ComboBox()
        Me.CBMarca = New System.Windows.Forms.ComboBox()
        Me.LPrecio = New System.Windows.Forms.Label()
        Me.NUDPrecio = New System.Windows.Forms.NumericUpDown()
        Me.LVolumen = New System.Windows.Forms.Label()
        Me.TBVolumen = New System.Windows.Forms.TextBox()
        Me.LGraduacion = New System.Windows.Forms.Label()
        Me.TBGraduacion = New System.Windows.Forms.TextBox()
        Me.TBProveedor = New System.Windows.Forms.TextBox()
        Me.LProveedor = New System.Windows.Forms.Label()
        Me.LStock = New System.Windows.Forms.Label()
        Me.NUDStock = New System.Windows.Forms.NumericUpDown()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.DGVProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.TableLayoutPanel2.SuspendLayout()
        CType(Me.NUDPrecio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NUDStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.LightGray
        Me.Panel2.Controls.Add(Me.Panel1)
        Me.Panel2.Controls.Add(Me.Panel3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(800, 361)
        Me.Panel2.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.AutoSize = True
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 122)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(800, 239)
        Me.Panel1.TabIndex = 3
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.DGVProductos)
        Me.Panel4.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(800, 239)
        Me.Panel4.TabIndex = 4
        '
        'DGVProductos
        '
        Me.DGVProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DGVProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVProductos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DGVProductos.Location = New System.Drawing.Point(0, 51)
        Me.DGVProductos.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.DGVProductos.Name = "DGVProductos"
        Me.DGVProductos.RowHeadersWidth = 51
        Me.DGVProductos.Size = New System.Drawing.Size(800, 188)
        Me.DGVProductos.TabIndex = 2
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.TableLayoutPanel1.Controls.Add(Me.BSuspender, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.BAgregar, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.BEditar, 1, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(800, 51)
        Me.TableLayoutPanel1.TabIndex = 3
        '
        'BSuspender
        '
        Me.BSuspender.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BSuspender.Location = New System.Drawing.Point(596, 10)
        Me.BSuspender.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BSuspender.Name = "BSuspender"
        Me.BSuspender.Size = New System.Drawing.Size(139, 30)
        Me.BSuspender.TabIndex = 1
        Me.BSuspender.Text = "Suspender"
        Me.BSuspender.UseVisualStyleBackColor = True
        '
        'BAgregar
        '
        Me.BAgregar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BAgregar.Location = New System.Drawing.Point(52, 11)
        Me.BAgregar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BAgregar.Name = "BAgregar"
        Me.BAgregar.Size = New System.Drawing.Size(162, 29)
        Me.BAgregar.TabIndex = 2
        Me.BAgregar.Text = "Agregar"
        Me.BAgregar.UseVisualStyleBackColor = True
        '
        'BEditar
        '
        Me.BEditar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BEditar.Location = New System.Drawing.Point(281, 11)
        Me.BEditar.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BEditar.Name = "BEditar"
        Me.BEditar.Size = New System.Drawing.Size(235, 28)
        Me.BEditar.TabIndex = 0
        Me.BEditar.Text = "Editar"
        Me.BEditar.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.TableLayoutPanel2)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(800, 122)
        Me.Panel3.TabIndex = 0
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.ColumnCount = 4
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel2.Controls.Add(Me.TBNombre, 3, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LNombre, 2, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.LCodigoBarra, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TBCodBarra, 1, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.CBCategoria, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.CBMarca, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.LPrecio, 0, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.NUDPrecio, 1, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LVolumen, 2, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.TBVolumen, 3, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LGraduacion, 2, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TBGraduacion, 3, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.TBProveedor, 3, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LProveedor, 2, 2)
        Me.TableLayoutPanel2.Controls.Add(Me.LStock, 0, 3)
        Me.TableLayoutPanel2.Controls.Add(Me.NUDStock, 1, 3)
        Me.TableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 4
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(800, 122)
        Me.TableLayoutPanel2.TabIndex = 0
        '
        'TBNombre
        '
        Me.TBNombre.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TBNombre.Location = New System.Drawing.Point(563, 95)
        Me.TBNombre.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TBNombre.Name = "TBNombre"
        Me.TBNombre.Size = New System.Drawing.Size(125, 22)
        Me.TBNombre.TabIndex = 15
        '
        'LNombre
        '
        Me.LNombre.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LNombre.AutoSize = True
        Me.LNombre.Location = New System.Drawing.Point(451, 98)
        Me.LNombre.Name = "LNombre"
        Me.LNombre.Size = New System.Drawing.Size(106, 16)
        Me.LNombre.TabIndex = 14
        Me.LNombre.Text = "Nombre Bebida:"
        Me.LNombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LCodigoBarra
        '
        Me.LCodigoBarra.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LCodigoBarra.AutoSize = True
        Me.LCodigoBarra.Location = New System.Drawing.Point(41, 7)
        Me.LCodigoBarra.Name = "LCodigoBarra"
        Me.LCodigoBarra.Size = New System.Drawing.Size(116, 16)
        Me.LCodigoBarra.TabIndex = 0
        Me.LCodigoBarra.Text = "Código de Barras:"
        '
        'TBCodBarra
        '
        Me.TBCodBarra.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TBCodBarra.Location = New System.Drawing.Point(163, 4)
        Me.TBCodBarra.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TBCodBarra.Name = "TBCodBarra"
        Me.TBCodBarra.Size = New System.Drawing.Size(150, 22)
        Me.TBCodBarra.TabIndex = 1
        '
        'CBCategoria
        '
        Me.CBCategoria.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CBCategoria.FormattingEnabled = True
        Me.CBCategoria.Location = New System.Drawing.Point(163, 33)
        Me.CBCategoria.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CBCategoria.Name = "CBCategoria"
        Me.CBCategoria.Size = New System.Drawing.Size(151, 24)
        Me.CBCategoria.TabIndex = 2
        Me.CBCategoria.Text = "CATEGORIAS"
        '
        'CBMarca
        '
        Me.CBMarca.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.CBMarca.FormattingEnabled = True
        Me.CBMarca.Location = New System.Drawing.Point(6, 33)
        Me.CBMarca.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.CBMarca.Name = "CBMarca"
        Me.CBMarca.Size = New System.Drawing.Size(151, 24)
        Me.CBMarca.TabIndex = 3
        Me.CBMarca.Text = "MARCA"
        '
        'LPrecio
        '
        Me.LPrecio.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LPrecio.AutoSize = True
        Me.LPrecio.Location = New System.Drawing.Point(108, 67)
        Me.LPrecio.Name = "LPrecio"
        Me.LPrecio.Size = New System.Drawing.Size(49, 16)
        Me.LPrecio.TabIndex = 4
        Me.LPrecio.Text = "Precio:"
        '
        'NUDPrecio
        '
        Me.NUDPrecio.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.NUDPrecio.DecimalPlaces = 2
        Me.NUDPrecio.Location = New System.Drawing.Point(163, 64)
        Me.NUDPrecio.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NUDPrecio.Maximum = New Decimal(New Integer() {100000000, 0, 0, 0})
        Me.NUDPrecio.Name = "NUDPrecio"
        Me.NUDPrecio.Size = New System.Drawing.Size(150, 22)
        Me.NUDPrecio.TabIndex = 5
        '
        'LVolumen
        '
        Me.LVolumen.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LVolumen.AutoSize = True
        Me.LVolumen.Location = New System.Drawing.Point(494, 7)
        Me.LVolumen.Name = "LVolumen"
        Me.LVolumen.Size = New System.Drawing.Size(63, 16)
        Me.LVolumen.TabIndex = 6
        Me.LVolumen.Text = "Volumen:"
        '
        'TBVolumen
        '
        Me.TBVolumen.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TBVolumen.Location = New System.Drawing.Point(563, 4)
        Me.TBVolumen.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TBVolumen.Name = "TBVolumen"
        Me.TBVolumen.Size = New System.Drawing.Size(125, 22)
        Me.TBVolumen.TabIndex = 7
        '
        'LGraduacion
        '
        Me.LGraduacion.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LGraduacion.AutoSize = True
        Me.LGraduacion.Location = New System.Drawing.Point(485, 37)
        Me.LGraduacion.Name = "LGraduacion"
        Me.LGraduacion.Size = New System.Drawing.Size(72, 16)
        Me.LGraduacion.TabIndex = 8
        Me.LGraduacion.Text = "Gradución:"
        '
        'TBGraduacion
        '
        Me.TBGraduacion.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TBGraduacion.Location = New System.Drawing.Point(563, 34)
        Me.TBGraduacion.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TBGraduacion.Name = "TBGraduacion"
        Me.TBGraduacion.Size = New System.Drawing.Size(125, 22)
        Me.TBGraduacion.TabIndex = 9
        '
        'TBProveedor
        '
        Me.TBProveedor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.TBProveedor.Location = New System.Drawing.Point(563, 64)
        Me.TBProveedor.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TBProveedor.Name = "TBProveedor"
        Me.TBProveedor.Size = New System.Drawing.Size(125, 22)
        Me.TBProveedor.TabIndex = 11
        '
        'LProveedor
        '
        Me.LProveedor.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LProveedor.AutoSize = True
        Me.LProveedor.Location = New System.Drawing.Point(483, 67)
        Me.LProveedor.Name = "LProveedor"
        Me.LProveedor.Size = New System.Drawing.Size(74, 16)
        Me.LProveedor.TabIndex = 10
        Me.LProveedor.Text = "Proveedor:"
        '
        'LStock
        '
        Me.LStock.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LStock.AutoSize = True
        Me.LStock.Location = New System.Drawing.Point(113, 98)
        Me.LStock.Name = "LStock"
        Me.LStock.Size = New System.Drawing.Size(44, 16)
        Me.LStock.TabIndex = 12
        Me.LStock.Text = "Stock:"
        Me.LStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'NUDStock
        '
        Me.NUDStock.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.NUDStock.Location = New System.Drawing.Point(163, 95)
        Me.NUDStock.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.NUDStock.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.NUDStock.Name = "NUDStock"
        Me.NUDStock.Size = New System.Drawing.Size(150, 22)
        Me.NUDStock.TabIndex = 13
        '
        'FormProductos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 361)
        Me.Controls.Add(Me.Panel2)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "FormProductos"
        Me.Text = "FormProductos"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        CType(Me.DGVProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.TableLayoutPanel2.ResumeLayout(False)
        Me.TableLayoutPanel2.PerformLayout()
        CType(Me.NUDPrecio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NUDStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LCodigoBarra As Label
    Friend WithEvents TBCodBarra As TextBox
    Friend WithEvents CBCategoria As ComboBox
    Friend WithEvents CBMarca As ComboBox
    Friend WithEvents LPrecio As Label
    Friend WithEvents NUDPrecio As NumericUpDown
    Friend WithEvents LVolumen As Label
    Friend WithEvents TBVolumen As TextBox
    Friend WithEvents LGraduacion As Label
    Friend WithEvents TBGraduacion As TextBox
    Friend WithEvents LProveedor As Label
    Friend WithEvents TBProveedor As TextBox
    Friend WithEvents DGVProductos As DataGridView
    Friend WithEvents BEditar As Button
    Friend WithEvents BSuspender As Button
    Friend WithEvents BAgregar As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents LStock As Label
    Friend WithEvents NUDStock As NumericUpDown
    Friend WithEvents TBNombre As TextBox
    Friend WithEvents LNombre As Label
End Class
