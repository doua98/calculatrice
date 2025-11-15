<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Btn_Plus = New System.Windows.Forms.Button()
        Me.Btn_Moins = New System.Windows.Forms.Button()
        Me.Btn_reset = New System.Windows.Forms.Button()
        Me.Btn_Equal = New System.Windows.Forms.Button()
        Me.Txta = New System.Windows.Forms.TextBox()
        Me.Btn_Fois = New System.Windows.Forms.Button()
        Me.Btn_Div = New System.Windows.Forms.Button()
        Me.Btn_Del = New System.Windows.Forms.Button()
        Me.Btn1 = New System.Windows.Forms.Button()
        Me.Btn2 = New System.Windows.Forms.Button()
        Me.Btn3 = New System.Windows.Forms.Button()
        Me.Btn4 = New System.Windows.Forms.Button()
        Me.Btn5 = New System.Windows.Forms.Button()
        Me.Btn6 = New System.Windows.Forms.Button()
        Me.Btn7 = New System.Windows.Forms.Button()
        Me.Btn8 = New System.Windows.Forms.Button()
        Me.Btn9 = New System.Windows.Forms.Button()
        Me.Btn0 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Btn_Plus
        '
        Me.Btn_Plus.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Plus.Location = New System.Drawing.Point(330, 20)
        Me.Btn_Plus.Name = "Btn_Plus"
        Me.Btn_Plus.Size = New System.Drawing.Size(75, 56)
        Me.Btn_Plus.TabIndex = 0
        Me.Btn_Plus.Text = "+"
        Me.Btn_Plus.UseVisualStyleBackColor = True
        '
        'Btn_Moins
        '
        Me.Btn_Moins.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Moins.Location = New System.Drawing.Point(425, 21)
        Me.Btn_Moins.Name = "Btn_Moins"
        Me.Btn_Moins.Size = New System.Drawing.Size(75, 56)
        Me.Btn_Moins.TabIndex = 1
        Me.Btn_Moins.Text = "-"
        Me.Btn_Moins.UseVisualStyleBackColor = True
        '
        'Btn_reset
        '
        Me.Btn_reset.Location = New System.Drawing.Point(330, 202)
        Me.Btn_reset.Name = "Btn_reset"
        Me.Btn_reset.Size = New System.Drawing.Size(170, 58)
        Me.Btn_reset.TabIndex = 2
        Me.Btn_reset.Text = "RESET"
        Me.Btn_reset.UseVisualStyleBackColor = True
        '
        'Btn_Equal
        '
        Me.Btn_Equal.Location = New System.Drawing.Point(330, 266)
        Me.Btn_Equal.Name = "Btn_Equal"
        Me.Btn_Equal.Size = New System.Drawing.Size(170, 53)
        Me.Btn_Equal.TabIndex = 3
        Me.Btn_Equal.Text = "="
        Me.Btn_Equal.UseVisualStyleBackColor = True
        '
        'Txta
        '
        Me.Txta.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txta.Location = New System.Drawing.Point(97, 34)
        Me.Txta.Multiline = True
        Me.Txta.Name = "Txta"
        Me.Txta.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.Txta.Size = New System.Drawing.Size(220, 68)
        Me.Txta.TabIndex = 0
        Me.Txta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Btn_Fois
        '
        Me.Btn_Fois.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Fois.Location = New System.Drawing.Point(330, 82)
        Me.Btn_Fois.Name = "Btn_Fois"
        Me.Btn_Fois.Size = New System.Drawing.Size(77, 55)
        Me.Btn_Fois.TabIndex = 7
        Me.Btn_Fois.Text = "*"
        Me.Btn_Fois.UseVisualStyleBackColor = True
        '
        'Btn_Div
        '
        Me.Btn_Div.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Div.Location = New System.Drawing.Point(426, 83)
        Me.Btn_Div.Name = "Btn_Div"
        Me.Btn_Div.Size = New System.Drawing.Size(75, 55)
        Me.Btn_Div.TabIndex = 8
        Me.Btn_Div.Text = "/"
        Me.Btn_Div.UseVisualStyleBackColor = True
        '
        'Btn_Del
        '
        Me.Btn_Del.Location = New System.Drawing.Point(330, 144)
        Me.Btn_Del.Name = "Btn_Del"
        Me.Btn_Del.Size = New System.Drawing.Size(171, 52)
        Me.Btn_Del.TabIndex = 9
        Me.Btn_Del.Text = "DELETE"
        Me.Btn_Del.UseVisualStyleBackColor = True
        '
        'Btn1
        '
        Me.Btn1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn1.Location = New System.Drawing.Point(97, 109)
        Me.Btn1.Name = "Btn1"
        Me.Btn1.Size = New System.Drawing.Size(67, 43)
        Me.Btn1.TabIndex = 10
        Me.Btn1.Text = "1"
        Me.Btn1.UseVisualStyleBackColor = True
        '
        'Btn2
        '
        Me.Btn2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn2.Location = New System.Drawing.Point(175, 108)
        Me.Btn2.Name = "Btn2"
        Me.Btn2.Size = New System.Drawing.Size(68, 43)
        Me.Btn2.TabIndex = 11
        Me.Btn2.Text = "2"
        Me.Btn2.UseVisualStyleBackColor = True
        '
        'Btn3
        '
        Me.Btn3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn3.Location = New System.Drawing.Point(249, 108)
        Me.Btn3.Name = "Btn3"
        Me.Btn3.Size = New System.Drawing.Size(68, 44)
        Me.Btn3.TabIndex = 12
        Me.Btn3.Text = "3"
        Me.Btn3.UseVisualStyleBackColor = True
        '
        'Btn4
        '
        Me.Btn4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn4.Location = New System.Drawing.Point(97, 170)
        Me.Btn4.Name = "Btn4"
        Me.Btn4.Size = New System.Drawing.Size(67, 46)
        Me.Btn4.TabIndex = 13
        Me.Btn4.Text = "4"
        Me.Btn4.UseVisualStyleBackColor = True
        '
        'Btn5
        '
        Me.Btn5.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn5.Location = New System.Drawing.Point(175, 170)
        Me.Btn5.Name = "Btn5"
        Me.Btn5.Size = New System.Drawing.Size(68, 46)
        Me.Btn5.TabIndex = 14
        Me.Btn5.Text = "5"
        Me.Btn5.UseVisualStyleBackColor = True
        '
        'Btn6
        '
        Me.Btn6.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn6.Location = New System.Drawing.Point(254, 170)
        Me.Btn6.Name = "Btn6"
        Me.Btn6.Size = New System.Drawing.Size(63, 46)
        Me.Btn6.TabIndex = 15
        Me.Btn6.Text = "6"
        Me.Btn6.UseVisualStyleBackColor = True
        '
        'Btn7
        '
        Me.Btn7.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn7.Location = New System.Drawing.Point(97, 233)
        Me.Btn7.Name = "Btn7"
        Me.Btn7.Size = New System.Drawing.Size(67, 40)
        Me.Btn7.TabIndex = 16
        Me.Btn7.Text = "7"
        Me.Btn7.UseVisualStyleBackColor = True
        '
        'Btn8
        '
        Me.Btn8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn8.Location = New System.Drawing.Point(175, 233)
        Me.Btn8.Name = "Btn8"
        Me.Btn8.Size = New System.Drawing.Size(68, 40)
        Me.Btn8.TabIndex = 17
        Me.Btn8.Text = "8"
        Me.Btn8.UseVisualStyleBackColor = True
        '
        'Btn9
        '
        Me.Btn9.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn9.Location = New System.Drawing.Point(254, 233)
        Me.Btn9.Name = "Btn9"
        Me.Btn9.Size = New System.Drawing.Size(63, 40)
        Me.Btn9.TabIndex = 18
        Me.Btn9.Text = "9"
        Me.Btn9.UseVisualStyleBackColor = True
        '
        'Btn0
        '
        Me.Btn0.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn0.Location = New System.Drawing.Point(97, 279)
        Me.Btn0.Name = "Btn0"
        Me.Btn0.Size = New System.Drawing.Size(215, 40)
        Me.Btn0.TabIndex = 19
        Me.Btn0.Text = "0"
        Me.Btn0.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Btn0)
        Me.Controls.Add(Me.Btn9)
        Me.Controls.Add(Me.Btn8)
        Me.Controls.Add(Me.Btn7)
        Me.Controls.Add(Me.Btn6)
        Me.Controls.Add(Me.Btn5)
        Me.Controls.Add(Me.Btn4)
        Me.Controls.Add(Me.Btn3)
        Me.Controls.Add(Me.Btn2)
        Me.Controls.Add(Me.Btn1)
        Me.Controls.Add(Me.Btn_Del)
        Me.Controls.Add(Me.Btn_Div)
        Me.Controls.Add(Me.Btn_Fois)
        Me.Controls.Add(Me.Txta)
        Me.Controls.Add(Me.Btn_Equal)
        Me.Controls.Add(Me.Btn_reset)
        Me.Controls.Add(Me.Btn_Moins)
        Me.Controls.Add(Me.Btn_Plus)
        Me.Name = "Form1"
        Me.Text = "FormCalcul"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Btn_Plus As Button
    Friend WithEvents Btn_Moins As Button
    Friend WithEvents Btn_reset As Button
    Friend WithEvents Btn_Equal As Button
    Friend WithEvents Txta As TextBox
    Friend WithEvents Btn_Fois As Button
    Friend WithEvents Btn_Div As Button
    Friend WithEvents Btn_Del As Button
    Friend WithEvents Btn1 As Button
    Friend WithEvents Btn2 As Button
    Friend WithEvents Btn3 As Button
    Friend WithEvents Btn4 As Button
    Friend WithEvents Btn5 As Button
    Friend WithEvents Btn6 As Button
    Friend WithEvents Btn7 As Button
    Friend WithEvents Btn8 As Button
    Friend WithEvents Btn9 As Button
    Friend WithEvents Btn0 As Button
End Class
