<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        OpenFileDialog1 = New OpenFileDialog()
        SaveFileDialog1 = New SaveFileDialog()
        TextBoxInputCSVFileName = New TextBox()
        ButtonCsvRead = New Button()
        DataGridViewCsv = New DataGridView()
        TextBoxOutputCSVFileName = New TextBox()
        ButtonCsvWrite = New Button()
        OpenFileDialog2 = New OpenFileDialog()
        OpenFileDialogCsv = New OpenFileDialog()
        SaveFileDialogCsv = New SaveFileDialog()
        OpenFileDialog3 = New OpenFileDialog()
        CType(DataGridViewCsv, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' TextBoxInputCSVFileName
        ' 
        TextBoxInputCSVFileName.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TextBoxInputCSVFileName.Location = New Point(12, 12)
        TextBoxInputCSVFileName.Name = "TextBoxInputCSVFileName"
        TextBoxInputCSVFileName.Size = New Size(641, 23)
        TextBoxInputCSVFileName.TabIndex = 0
        ' 
        ' ButtonCsvRead
        ' 
        ButtonCsvRead.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        ButtonCsvRead.Location = New Point(675, 12)
        ButtonCsvRead.Name = "ButtonCsvRead"
        ButtonCsvRead.Size = New Size(113, 23)
        ButtonCsvRead.TabIndex = 1
        ButtonCsvRead.Text = "CSV取得"
        ButtonCsvRead.UseVisualStyleBackColor = True
        ' 
        ' DataGridViewCsv
        ' 
        DataGridViewCsv.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        DataGridViewCsv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCsv.Location = New Point(12, 57)
        DataGridViewCsv.Name = "DataGridViewCsv"
        DataGridViewCsv.Size = New Size(776, 336)
        DataGridViewCsv.TabIndex = 2
        ' 
        ' TextBoxOutputCSVFileName
        ' 
        TextBoxOutputCSVFileName.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TextBoxOutputCSVFileName.Location = New Point(12, 412)
        TextBoxOutputCSVFileName.Name = "TextBoxOutputCSVFileName"
        TextBoxOutputCSVFileName.Size = New Size(641, 23)
        TextBoxOutputCSVFileName.TabIndex = 3
        ' 
        ' ButtonCsvWrite
        ' 
        ButtonCsvWrite.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        ButtonCsvWrite.Location = New Point(675, 412)
        ButtonCsvWrite.Name = "ButtonCsvWrite"
        ButtonCsvWrite.Size = New Size(113, 23)
        ButtonCsvWrite.TabIndex = 4
        ButtonCsvWrite.Text = "CSV出力"
        ButtonCsvWrite.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog2
        ' 
        OpenFileDialog2.FileName = "OpenFileDialog2"
        ' 
        ' OpenFileDialogCsv
        ' 
        OpenFileDialogCsv.FileName = "*.csv"
        OpenFileDialogCsv.InitialDirectory = ".￥"
        ' 
        ' SaveFileDialogCsv
        ' 
        SaveFileDialogCsv.Filter = "CSVファイル|*.csv|すべてのファイル|*.*"
        SaveFileDialogCsv.InitialDirectory = ".\"
        ' 
        ' OpenFileDialog3
        ' 
        OpenFileDialog3.FileName = "OpenFileDialog3"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(ButtonCsvWrite)
        Controls.Add(TextBoxOutputCSVFileName)
        Controls.Add(DataGridViewCsv)
        Controls.Add(ButtonCsvRead)
        Controls.Add(TextBoxInputCSVFileName)
        Name = "Form1"
        Text = "CSV読み書き"
        CType(DataGridViewCsv, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents TextBoxInputCSVFileName As TextBox
    Friend WithEvents ButtonCsvRead As Button
    Friend WithEvents DataGridViewCsv As DataGridView
    Friend WithEvents TextBoxOutputCSVFileName As TextBox
    Friend WithEvents ButtonCsvWrite As Button
    Friend WithEvents OpenFileDialog2 As OpenFileDialog
    Friend WithEvents OpenFileDialogCsv As OpenFileDialog
    Friend WithEvents SaveFileDialogCsv As SaveFileDialog
    Friend WithEvents OpenFileDialog3 As OpenFileDialog

End Class
