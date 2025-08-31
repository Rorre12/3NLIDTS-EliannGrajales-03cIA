using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_EliannGrajales_03cIA
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();

            // Configuracion inicial
            this.Text = "Conversor de Temperaturas";
            this.BackColor = System.Drawing.Color.LightGray;

            btncalcular.BackColor = System.Drawing.Color.SeaGreen;
            btncalcular.ForeColor = System.Drawing.Color.White;

            btnlimpiar.BackColor = System.Drawing.Color.IndianRed;
            btnlimpiar.ForeColor = System.Drawing.Color.White;

            btnsalir.BackColor = System.Drawing.Color.DimGray;
            btnsalir.ForeColor = System.Drawing.Color.White;
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtcelcius.Text) ||
                !string.IsNullOrEmpty(txtfarenheit.Text) ||
                !string.IsNullOrEmpty(txtkelvin.Text))
            {
                float ce, fa, ke;

                if (!string.IsNullOrEmpty(txtcelcius.Text))
                {
                    if (float.TryParse(txtcelcius.Text, out ce))
                    {
                        fa = (ce * 9f / 5f) + 32f;
                        ke = ce + 273.15f;

                        txtfarenheit.Text = fa.ToString("0.00");
                        txtkelvin.Text = ke.ToString("0.00");

                        AgregarHistorial($"{ce} °C = {fa:0.00} °F = {ke:0.00} K");
                    }
                    else
                        MostrarError();
                }
                else if (!string.IsNullOrEmpty(txtfarenheit.Text))
                {
                    if (float.TryParse(txtfarenheit.Text, out fa))
                    {
                        ce = (fa - 32f) * 5f / 9f;
                        ke = ce + 273.15f;

                        txtcelcius.Text = ce.ToString("0.00");
                        txtkelvin.Text = ke.ToString("0.00");

                        AgregarHistorial($"{fa} °F = {ce:0.00} °C = {ke:0.00} K");
                    }
                    else
                        MostrarError();
                }
                else if (!string.IsNullOrEmpty(txtkelvin.Text))
                {
                    if (float.TryParse(txtkelvin.Text, out ke))
                    {
                        ce = ke - 273.15f;
                        fa = (ce * 9f / 5f) + 32f;

                        txtcelcius.Text = ce.ToString("0.00");
                        txtfarenheit.Text = fa.ToString("0.00");

                        AgregarHistorial($"{ke} K = {ce:0.00} °C = {fa:0.00} °F");
                    }
                    else
                        MostrarError();
                }
            }
            else
            {
                MessageBox.Show("Ingresa al menos un valor", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            ClearInputs();
            MessageBox.Show("Campos limpiados", "Limpieza", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Deseas salir del programa?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                this.Close();
        }

        private void ClearInputs()
        {
            txtfarenheit.Clear();
            txtkelvin.Clear();
            txtcelcius.Clear();
        }

        private void MostrarError()
        {
            MessageBox.Show("Ingresa valores numericos validos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AgregarHistorial(string texto)
        {
            lstHistorial.Items.Add(texto);
        }



        private void lstHistorial_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void txtkelvin_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtfarenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcelcius_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
