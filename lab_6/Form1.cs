using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_6
{
    public partial class Form1 : Form
    {
        int N = 1; 
        int i = 0;
        int j = 0;
        int Change;
        double[,] A = new double[6, 6];
        double[,] A_copy = new double[6, 6]; 
        double[] B = new double[6]; 
        double[] B_copy = new double[6]; 
        double[] X = new double[6]; 
        public Form1()
        {
            InitializeComponent();
        }
        private void Decomp(int N, ref int Change)
        {
            int i, j, k;
            double R;
            Change = 1;

            int maxRow = 1;
            double maxVal = Math.Abs(A[1, 1]);
            for (i = 2; i <= N; i++)
            {
                if (Math.Abs(A[i, 1]) > maxVal)
                {
                    maxVal = Math.Abs(A[i, 1]);
                    maxRow = i;
                }
            }

            if (maxRow != 1)
            {
                Change = maxRow;
                for (j = 1; j <= N; j++)
                {
                    double temp = A[1, j];
                    A[1, j] = A[maxRow, j];
                    A[maxRow, j] = temp;
                }
            }

            for (i = 2; i <= N; i++)
            {
                A[1, i] = A[1, i] / A[1, 1];
            }

            for (i = 2; i <= N; i++)
            {
                for (k = i; k <= N; k++)
                {
                    R = 0;
                    for (j = 1; j < i; j++)
                    {
                        R = R + A[k, j] * A[j, i];
                    }
                    A[k, i] = A[k, i] - R;
                }

                if (i < N)
                {
                    for (k = i + 1; k <= N; k++)
                    {
                        R = 0;
                        for (j = 1; j < i; j++)
                        {
                            R = R + A[i, j] * A[j, k];
                        }
                        A[i, k] = (A[i, k] - R) / A[i, i];
                    }
                }
            }

            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = Convert.ToString(Math.Round(A[i + 1, j + 1], 4));
                }
        }

        private void Solve(int Change, int N)
        {
            int i, j;
            double R;

            if (Change != 1)
            {
                double temp = B[1];
                B[1] = B[Change];
                B[Change] = temp;
            }

            B[1] = B[1] / A[1, 1];
            for (i = 2; i <= N; i++)
            {
                R = 0;
                for (j = 1; j < i; j++)
                {
                    R = R + A[i, j] * B[j];
                }
                B[i] = (B[i] - R) / A[i, i];
            }

            
            X[N] = B[N];
            for (i = N - 1; i >= 1; i--)
            {
                R = 0;
                for (j = i + 1; j <= N; j++)
                {
                    R = R + A[i, j] * X[j];
                }
                X[i] = B[i] - R;
            }
        }
        private void GaussMethod(int N)
        {
            int i, j, k;
            double maxEl, temp;
            int maxRow;

            for (k = 1; k <= N; k++)
            {

                maxEl = Math.Abs(A_copy[k, k]);
                maxRow = k;
                for (i = k + 1; i <= N; i++)
                {
                    if (Math.Abs(A_copy[i, k]) > maxEl)
                    {
                        maxEl = Math.Abs(A_copy[i, k]);
                        maxRow = i;
                    }
                }


                if (maxRow != k)
                {
                    for (j = k; j <= N; j++)
                    {
                        temp = A_copy[k, j];
                        A_copy[k, j] = A_copy[maxRow, j];
                        A_copy[maxRow, j] = temp;
                    }
                    temp = B_copy[k];
                    B_copy[k] = B_copy[maxRow];
                    B_copy[maxRow] = temp;
                }

      
                for (i = k + 1; i <= N; i++)
                {
                    double coef = A_copy[i, k] / A_copy[k, k];
                    B_copy[i] = B_copy[i] - coef * B_copy[k];
                    for (j = k; j <= N; j++)
                    {
                        A_copy[i, j] = A_copy[i, j] - coef * A_copy[k, j];
                    }
                }
            }


            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = Convert.ToString(Math.Round(A_copy[i + 1, j + 1], 4));
                }

            for (i = N; i >= 1; i--)
            {
                X[i] = B_copy[i];
                for (j = i + 1; j <= N; j++)
                {
                    X[i] = X[i] - A_copy[i, j] * X[j];
                }
                X[i] = X[i] / A_copy[i, i];
            }
        }
        private void BСreateGrid_Click(object sender, EventArgs e)
        {
            bool exc_A = false;
            bool exc_B = false;

    
            for (i = 1; i <= N; i++)
                for (j = 1; j <= N; j++)
                {
                    try
                    {
                        A[i, j] = Convert.ToDouble(A_matrix_dgv[j - 1, i - 1].Value);
                        A_copy[i, j] = A[i, j]; 
                    }
                    catch
                    {
                        A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Red;
                        exc_A = true;
                    }
                }

        
            for (j = 0; j < N; j++)
            {
                try
                {
                    B[j + 1] = Convert.ToDouble(B_vector_dgv[0, j].Value);
                    B_copy[j + 1] = B[j + 1]; 
                }
                catch
                {
                    B_vector_dgv[0, j].Style.ForeColor = Color.Red;
                    exc_B = true;
                }
            }

            if (exc_A || exc_B)
            {
                MessageBox.Show("Помилка введення!");
                return;
            }

           
            if (comboBoxMethod.SelectedIndex == 0)
            {
                // Метод LU-перетворення
                Decomp(N, ref Change);
                Solve(Change, N);
            }
            else
            {
              
                GaussMethod(N);
            }

          
            for (i = 0; i < N; i++)
            {
                X_vector_dgv[0, i].Value = Math.Round(X[i + 1], 6).ToString();
            }

            MessageBox.Show("Розв'язок знайдено методом: " + comboBoxMethod.Text);
        }

        private void BClear_Click(object sender, EventArgs e)
        {
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    A_matrix_dgv[j, i].Value = "";
                    C_matrix_dgv[j, i].Value = "";
                }
            for (j = 0; j < N; j++)
            {
                B_vector_dgv[0, j].Value = "";
                X_vector_dgv[0, j].Value = "";
            }
        }

        private void BClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            X_vector_dgv.ReadOnly = true;

           
            A_matrix_dgv.AllowUserToAddRows = false;
            B_vector_dgv.AllowUserToAddRows = false;
            X_vector_dgv.AllowUserToAddRows = false;
            C_matrix_dgv.AllowUserToAddRows = false;

       
            A_matrix_dgv.ColumnCount = 1;
            A_matrix_dgv.RowCount = 1;
            X_vector_dgv.ColumnCount = 1;
            X_vector_dgv.RowCount = 1;
            B_vector_dgv.ColumnCount = 1;
            B_vector_dgv.RowCount = 1;
            C_matrix_dgv.ColumnCount = 1;
            C_matrix_dgv.RowCount = 1;

            
            comboBoxMethod.Items.Add("Метод LU-перетворення");
            comboBoxMethod.Items.Add("Метод Гауса");
            comboBoxMethod.SelectedIndex = 0;
        }

        private void NUD_rozmir_ValueChanged(object sender, EventArgs e)
        {
            N = Convert.ToInt16(NUD_rozmir.Value);
            A_matrix_dgv.RowCount = N;
            A_matrix_dgv.ColumnCount = N;
            X_vector_dgv.RowCount = N;
            B_vector_dgv.RowCount = N;
            C_matrix_dgv.RowCount = N;
            C_matrix_dgv.ColumnCount = N;
        }

        private void A_matrix_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            A_matrix_dgv.CurrentCell.Style.ForeColor = Color.Black;
        }

        private void C_matrix_dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void сomboBoxMethod_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}