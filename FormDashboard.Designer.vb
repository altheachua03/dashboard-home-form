<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PanelMenu = New Panel()
        Label1 = New Label()
        ButtonLogout = New Button()
        ButtonReports = New Button()
        ButtonInventory = New Button()
        ButtonHome = New Button()
        PanelProducts = New Panel()
        LabelProductCount = New Label()
        LabelProductTitle = New Label()
        PanelSales = New Panel()
        LabelSalesCount = New Label()
        LabelSalesTitle = New Label()
        PanelOrders = New Panel()
        LabelTotalOrders = New Label()
        LabelOrdersTitle = New Label()
        PanelMenu.SuspendLayout()
        PanelProducts.SuspendLayout()
        PanelSales.SuspendLayout()
        PanelOrders.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelMenu
        ' 
        PanelMenu.BackColor = Color.DarkBlue
        PanelMenu.Controls.Add(Label1)
        PanelMenu.Controls.Add(ButtonLogout)
        PanelMenu.Controls.Add(ButtonReports)
        PanelMenu.Controls.Add(ButtonInventory)
        PanelMenu.Controls.Add(ButtonHome)
        PanelMenu.Dock = DockStyle.Left
        PanelMenu.Location = New Point(0, 0)
        PanelMenu.Name = "PanelMenu"
        PanelMenu.Size = New Size(200, 450)
        PanelMenu.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(21, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(160, 37)
        Label1.TabIndex = 4
        Label1.Text = "Dashboard"
        ' 
        ' ButtonLogout
        ' 
        ButtonLogout.FlatStyle = FlatStyle.Flat
        ButtonLogout.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        ButtonLogout.ForeColor = Color.White
        ButtonLogout.Location = New Point(3, 290)
        ButtonLogout.Name = "ButtonLogout"
        ButtonLogout.Size = New Size(194, 45)
        ButtonLogout.TabIndex = 3
        ButtonLogout.Text = "Logout"
        ButtonLogout.UseVisualStyleBackColor = True
        ' 
        ' ButtonReports
        ' 
        ButtonReports.FlatStyle = FlatStyle.Flat
        ButtonReports.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        ButtonReports.ForeColor = Color.White
        ButtonReports.Location = New Point(3, 239)
        ButtonReports.Name = "ButtonReports"
        ButtonReports.Size = New Size(194, 45)
        ButtonReports.TabIndex = 2
        ButtonReports.Text = "Reports"
        ButtonReports.UseVisualStyleBackColor = True
        ' 
        ' ButtonInventory
        ' 
        ButtonInventory.FlatStyle = FlatStyle.Flat
        ButtonInventory.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        ButtonInventory.ForeColor = Color.White
        ButtonInventory.Location = New Point(3, 188)
        ButtonInventory.Name = "ButtonInventory"
        ButtonInventory.Size = New Size(194, 45)
        ButtonInventory.TabIndex = 1
        ButtonInventory.Text = "Inventory"
        ButtonInventory.UseVisualStyleBackColor = True
        ' 
        ' ButtonHome
        ' 
        ButtonHome.FlatStyle = FlatStyle.Flat
        ButtonHome.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonHome.ForeColor = Color.White
        ButtonHome.Location = New Point(3, 137)
        ButtonHome.Name = "ButtonHome"
        ButtonHome.Size = New Size(194, 45)
        ButtonHome.TabIndex = 0
        ButtonHome.Text = "Home"
        ButtonHome.UseVisualStyleBackColor = True
        ' 
        ' PanelProducts
        ' 
        PanelProducts.BackColor = Color.White
        PanelProducts.BorderStyle = BorderStyle.FixedSingle
        PanelProducts.Controls.Add(LabelProductCount)
        PanelProducts.Controls.Add(LabelProductTitle)
        PanelProducts.Location = New Point(245, 53)
        PanelProducts.Name = "PanelProducts"
        PanelProducts.Size = New Size(250, 120)
        PanelProducts.TabIndex = 2
        ' 
        ' LabelProductCount
        ' 
        LabelProductCount.AutoSize = True
        LabelProductCount.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        LabelProductCount.Location = New Point(90, 65)
        LabelProductCount.Name = "LabelProductCount"
        LabelProductCount.Size = New Size(56, 32)
        LabelProductCount.TabIndex = 1
        LabelProductCount.Text = "100"
        ' 
        ' LabelProductTitle
        ' 
        LabelProductTitle.AutoSize = True
        LabelProductTitle.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelProductTitle.ForeColor = Color.DarkBlue
        LabelProductTitle.Location = New Point(13, 14)
        LabelProductTitle.Name = "LabelProductTitle"
        LabelProductTitle.Size = New Size(159, 32)
        LabelProductTitle.TabIndex = 0
        LabelProductTitle.Text = "Total Product"
        ' 
        ' PanelSales
        ' 
        PanelSales.BackColor = Color.White
        PanelSales.BorderStyle = BorderStyle.FixedSingle
        PanelSales.Controls.Add(LabelSalesCount)
        PanelSales.Controls.Add(LabelSalesTitle)
        PanelSales.Location = New Point(516, 53)
        PanelSales.Name = "PanelSales"
        PanelSales.Size = New Size(250, 120)
        PanelSales.TabIndex = 3
        ' 
        ' LabelSalesCount
        ' 
        LabelSalesCount.AutoSize = True
        LabelSalesCount.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        LabelSalesCount.Location = New Point(59, 65)
        LabelSalesCount.Name = "LabelSalesCount"
        LabelSalesCount.Size = New Size(120, 32)
        LabelSalesCount.TabIndex = 1
        LabelSalesCount.Text = "₱ 50, 000"
        ' 
        ' LabelSalesTitle
        ' 
        LabelSalesTitle.AutoSize = True
        LabelSalesTitle.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        LabelSalesTitle.ForeColor = Color.DarkBlue
        LabelSalesTitle.Location = New Point(17, 14)
        LabelSalesTitle.Name = "LabelSalesTitle"
        LabelSalesTitle.Size = New Size(129, 32)
        LabelSalesTitle.TabIndex = 0
        LabelSalesTitle.Text = "Total Sales"
        ' 
        ' PanelOrders
        ' 
        PanelOrders.BackColor = Color.White
        PanelOrders.BorderStyle = BorderStyle.FixedSingle
        PanelOrders.Controls.Add(LabelTotalOrders)
        PanelOrders.Controls.Add(LabelOrdersTitle)
        PanelOrders.Location = New Point(786, 53)
        PanelOrders.Name = "PanelOrders"
        PanelOrders.Size = New Size(250, 120)
        PanelOrders.TabIndex = 4
        ' 
        ' LabelTotalOrders
        ' 
        LabelTotalOrders.AutoSize = True
        LabelTotalOrders.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        LabelTotalOrders.Location = New Point(102, 65)
        LabelTotalOrders.Name = "LabelTotalOrders"
        LabelTotalOrders.Size = New Size(42, 32)
        LabelTotalOrders.TabIndex = 1
        LabelTotalOrders.Text = "75"
        ' 
        ' LabelOrdersTitle
        ' 
        LabelOrdersTitle.AutoSize = True
        LabelOrdersTitle.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold)
        LabelOrdersTitle.ForeColor = Color.DarkBlue
        LabelOrdersTitle.Location = New Point(15, 14)
        LabelOrdersTitle.Name = "LabelOrdersTitle"
        LabelOrdersTitle.Size = New Size(147, 32)
        LabelOrdersTitle.TabIndex = 0
        LabelOrdersTitle.Text = "Total Orders"
        ' 
        ' FormDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1084, 450)
        Controls.Add(PanelOrders)
        Controls.Add(PanelSales)
        Controls.Add(PanelProducts)
        Controls.Add(PanelMenu)
        IsMdiContainer = True
        Name = "FormDashboard"
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        PanelMenu.ResumeLayout(False)
        PanelMenu.PerformLayout()
        PanelProducts.ResumeLayout(False)
        PanelProducts.PerformLayout()
        PanelSales.ResumeLayout(False)
        PanelSales.PerformLayout()
        PanelOrders.ResumeLayout(False)
        PanelOrders.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PanelMenu As Panel
    Friend WithEvents ButtonReports As Button
    Friend WithEvents ButtonInventory As Button
    Friend WithEvents ButtonHome As Button
    Friend WithEvents ButtonLogout As Button
    Friend WithEvents PanelProducts As Panel
    Friend WithEvents PanelSales As Panel
    Friend WithEvents PanelOrders As Panel
    Friend WithEvents LabelProductCount As Label
    Friend WithEvents LabelProductTitle As Label
    Friend WithEvents LabelSalesTitle As Label
    Friend WithEvents LabelSalesCount As Label
    Friend WithEvents LabelTotalOrders As Label
    Friend WithEvents LabelOrdersTitle As Label
    Friend WithEvents Label1 As Label

End Class
