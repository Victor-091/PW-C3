    using System;
    using System.Drawing;
    using System.Windows.Forms;

    namespace BusControlSystem
    {
        partial class LoginForm
        {
            private System.ComponentModel.IContainer components = null;

            protected void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
            }

            #region Windows Form Designer generated code

            private void InitializeComponent()
            {
                this.lblTitulo = new System.Windows.Forms.Label();
                this.lblUsuario = new System.Windows.Forms.Label();
                this.lblClave = new System.Windows.Forms.Label();
                this.txtUsuario = new System.Windows.Forms.TextBox();
                this.txtClave = new System.Windows.Forms.TextBox();
                this.btnLogin = new System.Windows.Forms.Button();
                this.SuspendLayout();
                // 
                // lblTitulo
                // 
                this.lblTitulo.AutoSize = true;
                this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
                this.lblTitulo.Location = new System.Drawing.Point(105, 25);
                this.lblTitulo.Name = "lblTitulo";
                this.lblTitulo.Size = new System.Drawing.Size(161, 30);
                this.lblTitulo.TabIndex = 0;
                this.lblTitulo.Text = "Inicio de Sesión";
                // 
                // lblUsuario
                // 
                this.lblUsuario.AutoSize = true;
                this.lblUsuario.Location = new System.Drawing.Point(60, 85);
                this.lblUsuario.Name = "lblUsuario";
                this.lblUsuario.Size = new System.Drawing.Size(57, 15);
                this.lblUsuario.TabIndex = 1;
                this.lblUsuario.Text = "Usuario:";
                // 
                // lblClave
                // 
                this.lblClave.AutoSize = true;
                this.lblClave.Location = new System.Drawing.Point(60, 135);
                this.lblClave.Name = "lblClave";
                this.lblClave.Size = new System.Drawing.Size(39, 15);
                this.lblClave.TabIndex = 2;
                this.lblClave.Text = "Clave:";
                // 
                // txtUsuario
                // 
                this.txtUsuario.Location = new System.Drawing.Point(60, 103);
                this.txtUsuario.Name = "txtUsuario";
                this.txtUsuario.Size = new System.Drawing.Size(230, 23);
                this.txtUsuario.TabIndex = 3;
                // 
                // txtClave
                // 
                this.txtClave.Location = new System.Drawing.Point(60, 153);
                this.txtClave.Name = "txtClave";
                this.txtClave.PasswordChar = '*';
                this.txtClave.Size = new System.Drawing.Size(230, 23);
                this.txtClave.TabIndex = 4;
                // 
                // btnLogin
                // 
                this.btnLogin.Location = new System.Drawing.Point(60, 200);
                this.btnLogin.Name = "btnLogin";
                this.btnLogin.Size = new System.Drawing.Size(230, 35);
                this.btnLogin.TabIndex = 5;
                this.btnLogin.Text = "Iniciar Sesión";
                this.btnLogin.UseVisualStyleBackColor = true;
                this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
                // 
                // LoginForm
                // 
                this.AcceptButton = this.btnLogin;
                this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(360, 270);
                this.Controls.Add(this.btnLogin);
                this.Controls.Add(this.txtClave);
                this.Controls.Add(this.txtUsuario);
                this.Controls.Add(this.lblClave);
                this.Controls.Add(this.lblUsuario);
                this.Controls.Add(this.lblTitulo);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                this.Name = "LoginForm";
                this.Text = "Login - Bus Control System";
                this.ResumeLayout(false);
                this.PerformLayout();
            }

            private void SuspendLayout()
            {
                throw new NotImplementedException();
            }

            private void PerformLayout()
            {
                throw new NotImplementedException();
            }

            private void ResumeLayout(bool v)
            {
                throw new NotImplementedException();
            }

            private void btnLogin_Click(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }

            #endregion

            private System.Windows.Forms.Label lblTitulo;
            private System.Windows.Forms.Label lblUsuario;
            private System.Windows.Forms.Label lblClave;
            private System.Windows.Forms.TextBox txtUsuario;
            private System.Windows.Forms.TextBox txtClave;
            private System.Windows.Forms.Button btnLogin;

            public Button AcceptButton { get; private set; }
            public SizeF AutoScaleDimensions { get; private set; }
            public AutoScaleMode AutoScaleMode { get; private set; }
            public Size ClientSize { get; private set; }
            public object Controls { get; private set; }
            public FormBorderStyle FormBorderStyle { get; private set; }
            public bool MaximizeBox { get; private set; }
            public FormStartPosition StartPosition { get; private set; }
            public string Name { get; private set; }
            public string Text { get; private set; }
        }
    }
