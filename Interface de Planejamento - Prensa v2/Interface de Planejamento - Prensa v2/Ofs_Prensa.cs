using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using nameSpaceWF;

namespace Interface_de_Planejamento___Prensa_v2
{
    public partial class Ofs_Prensa : Form
    {
        DataTable Data = new DataTable();
        DataTable OFOPE = new DataTable();
        DataTable Tempo = new DataTable();
        CLS_BDCONECTA Conn = new CLS_BDCONECTA();
        string[,] plano;
        string Atualiza="S";
        string opeNUM;
        string planID;
        
        public Ofs_Prensa(string[,]Plan,string IDP,string NUMOP)
        {
            InitializeComponent();

            plano = Plan;
            planID = IDP;
            opeNUM = NUMOP;

            cbAtu();
            CriaGrid();
            AtualizaGrid();

            Pesquisa();
        }
        private void btSALVA_Click(object sender, EventArgs e)
        {
            if (opeNUM == (dgwOPE.RowCount-1).ToString())
            {
                if (dgwOFS.Rows[0].Cells[0].Value == null)
                {
                    DialogResult YN=MessageBox.Show("Deseja lançar OF's para os operadores?","Tem certeza?",MessageBoxButtons.YesNo);

                    if (YN == DialogResult.Yes)
                    {
                        OFOPE.DefaultView.RowFilter = String.Empty;
                        dgwLINK.Refresh();

                        string insert = "";

                        string del = "delete from prensa0132 where ID=" + planID;

                        for (int i = 0; i < OFOPE.Rows.Count; i++)
                        {
                            string[,] horario = Conn.FastSelect("select horario from prensa5032 where operador=(select CODIGO from CADASTRO_FUNCIONARIO where NOME='"+ dgwLINK.Rows[i].Cells[6].Value + "') group by horario");                            
                            
                            string[,] cod = Conn.FastSelect("select CODIGO from CADASTRO_FUNCIONARIO where NOME='" + dgwLINK.Rows[i].Cells[6].Value + "'");
                            string[,] maq = Conn.FastSelect("select ID from prensa5030 where PRENSA='" + dgwLINK.Rows[i].Cells[4].Value + "'");

                            insert += " insert into prensa0132 values(" + planID + ",'" + cod[0, 0] + "'," + maq[0, 0] + "," + horario[0, 0] + ",'" + dgwLINK.Rows[i].Cells[0].Value + "') ";
                        }
                        Conn.Play("", "", del);
                        Conn.Play("", insert, "");
                        MessageBox.Show("OF's progamadas para os operadores do plano " + planID);
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Existem OF's sem operadores!");
                }
            }
            else
            {
                MessageBox.Show("Faltam operadores!");
            }
            AtualizaGrid();
        }
        private void btHORARIO_Click(object sender, EventArgs e)
        {
            Horarios Abre = new Horarios(this);
            Abre.Show();
        }

        #region GRID
        public void CriaGrid()
        {
            Data.Columns.Add("OF", typeof(string));
            Data.Columns.Add("DESCRIÇÃO", typeof(string));
            Data.Columns.Add("QTD", typeof(string));
            Data.Columns.Add("TIPO", typeof(string));
            Data.Columns.Add("MAQUINA", typeof(string));
            Data.Columns.Add("TEMPO", typeof(string));

            OFOPE.Columns.Add("OF", typeof(string));
            OFOPE.Columns.Add("DESCRIÇÃO", typeof(string));
            OFOPE.Columns.Add("QTD", typeof(string));
            OFOPE.Columns.Add("TIPO", typeof(string));
            OFOPE.Columns.Add("MAQUINA", typeof(string));
            OFOPE.Columns.Add("TEMPO", typeof(string));
            OFOPE.Columns.Add("Operador", typeof(string));

            Tempo.Columns.Add("Operador", typeof(string));            
            Tempo.Columns.Add("Tempo", typeof(string));
            Tempo.Columns.Add("Horario", typeof(string));
        }
        public void AtualizaGrid()
        {
            if (Atualiza == "S")
            {
                for (int i = 0; i < plano.GetLength(0); i++)
                {
                    if (plano[i, 0] != null)
                    {
                        Data.Rows.Add(plano[i, 0], plano[i, 1], plano[i, 2], plano[i, 3], plano[i, 4], plano[i, 5]);
                    }
                }
                dgwOFS.DataSource = Data;
                
                dgwLINK.DataSource = OFOPE;
                dgwLINK.Columns[6].Visible = false;
            }
            else
            {
                dgwOFS.DataSource = Data;
                dgwLINK.DataSource = OFOPE;
                Calcula();

                OFOPE.DefaultView.RowFilter = "Operador = '" + cbOPE1.Text + "'";

            }

            dgwOPE.DataSource = Tempo;
            
        }        
        #endregion

        public void cbAtu()
        {
            string[,] operador = Conn.FastSelect("select NOME from CADASTRO_FUNCIONARIO  where COD_CC=24 and ATIVO<>0 order by 1");
            for (int i = 0; i < operador.GetLength(0); i++)
            {
                cbOPE1.Items.Add(operador[i, 0].ToUpper());                
            }
        }
        public void Calcula()
        {
            OFOPE.DefaultView.RowFilter = String.Empty;
            string[,] operador = Conn.FastSelect("select NOME,0 TEMPO,case when horario=0 then 'MANHA' when horario=1 then'TARDE' else 'NOITE' end as HORA " +
                "from CADASTRO_FUNCIONARIO  " +
                "left join prensa5032 on CODIGO = operador " +
                "where COD_CC = 24 and ATIVO <> 0 " +
                "group by codigo, nome, horario order by 1 ");

            for(int i = 0; i < dgwLINK.RowCount; i++)
            {
                for(int o =0; o < operador.GetLength(0); o++)
                {
                    if (dgwLINK.Rows[i].Cells[6].Value!=null && dgwLINK.Rows[i].Cells[6].Value.ToString() == operador[o,0].ToUpper())
                    {
                        operador[o, 1] = (float.Parse(operador[o, 1]) + float.Parse(dgwLINK.Rows[i].Cells[5].Value.ToString())).ToString();
                    }
                }
                
            }

            Tempo.Rows.Clear();
            for(int i = 0; i < operador.GetLength(0); i++)
            {
                if (operador[i, 1] != "0")
                {
                    
                    Tempo.Rows.Add(operador[i, 0].ToUpper(), ((12.5)*(float.Parse(operador[i, 1]))).ToString()+"%",operador[i,2]);
                }
            }

        }
        public void Pesquisa()
        {
            string[,] teste = Conn.FastSelect("select * from prensa0132 where ID="+planID);
            if (teste[0,0]!=null) 
            {
                string[,] verifica = Conn.FastSelect("select PCP_Capa_OF.NUM_OF,descr_prd_pr5030,qtde_prensa0131,familia_prensa0131,PRENSA,temp_prensa0131,NOME from prensa0132 " +
                    "left join prensa5030 on prensa5030.ID = MAQUINA " +
                    "left join prensa0131 on of_prensa0131 = prensa0132.NUM_OF and prensa0131.ID=prensa0132.ID " +
                    "left join CADASTRO_FUNCIONARIO on CODIGO = OPERADOR " +
                    "left join PCP_Capa_OF on PCP_Capa_OF.NUM_OF = prensa0132.NUM_OF " +
                    "left join pr5030 on cod_prd_pr5030 = PCP_Capa_OF.COD_PROD " +
                    "where prensa0132.ID =" + planID +
                    " group by PCP_Capa_OF.NUM_OF,descr_prd_pr5030,qtde_prensa0131,familia_prensa0131,PRENSA,temp_prensa0131,NOME");

                if (verifica[0, 0] != null)
                {
                    for (int i = 0; i < verifica.GetLength(0); i++)
                    {
                        OFOPE.Rows.Add(verifica[i, 0], verifica[i, 1], verifica[i, 2], verifica[i, 3], verifica[i, 4], verifica[i, 5], verifica[i, 6].ToUpper());
                    }
                    Atualiza = "N";
                    Data.Rows.Clear();
                    AtualizaGrid();
                }
                for (int i = 0; i < plano.GetLength(0); i++)
                {
                    if (plano[i, 0] != null)
                    {
                        string[,] procura = Conn.FastSelect("select * from prensa0132 where NUM_OF=" + plano[i, 0] + " and ID=" + planID);

                        if (procura[0, 0] == null)
                        {
                            Data.Rows.Add(plano[i, 0], plano[i, 1], plano[i, 2], plano[i, 3], plano[i, 4], plano[i, 5]);
                        }
                    }
                }
                AtualizaGrid();
            }
        }

        #region Magia
        private void dgwOFS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (cbOPE1.Text != "")
            {
                Atualiza = "N";
                OFOPE.Rows.Add(
                      dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[0].Value
                    , dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[1].Value
                    , dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[2].Value
                    , dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[3].Value
                    , dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[4].Value
                    , dgwOFS.Rows[dgwOFS.SelectedCells[0].RowIndex].Cells[5].Value
                    , cbOPE1.Text
                    );

                Data.Rows.RemoveAt(dgwOFS.SelectedCells[0].RowIndex);
                AtualizaGrid();
            }
            else
            {
                MessageBox.Show("Favor selecionar Operador!");
            }
        }
        private void dgwLINK_KeyPress(object sender, KeyPressEventArgs e)
        {
            string of = dgwLINK.Rows[dgwLINK.SelectedCells[0].RowIndex].Cells[0].Value.ToString();
            OFOPE.DefaultView.RowFilter = String.Empty;
            int index = 0;
            for(int i = 0; i < dgwLINK.RowCount-1; i++)
            {
                if (of == dgwLINK.Rows[i].Cells[0].Value.ToString())
                {
                    index = i;
                }
            }

            if (e.KeyChar == (char)Keys.Back)
            {
                Atualiza = "N";
                Data.Rows.Add(
                      of
                    , dgwLINK.Rows[index].Cells[1].Value
                    , dgwLINK.Rows[index].Cells[2].Value
                    , dgwLINK.Rows[index].Cells[3].Value
                    , dgwLINK.Rows[index].Cells[4].Value
                    , dgwLINK.Rows[index].Cells[5].Value                    
                    );

                
                OFOPE.Rows.RemoveAt(index);                
                AtualizaGrid();
            }
        }
        private void cbOPE1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Atualiza = "N";
            AtualizaGrid();
        }
        private void dgwOPE_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cbOPE1.SelectedItem = dgwOPE.Rows[dgwOPE.SelectedCells[0].RowIndex].Cells[0].Value.ToString();
        }


        #endregion

        
    }
}
