using nameSpaceWF;
using System;
using System.Data;
using System.Windows.Forms;

namespace Interface_de_Planejamento___Prensa_v2
{
    public partial class Form1 : Form
    {
        DataTable Data = new DataTable();
        DataTable Maq = new DataTable();
        DataTable Fam = new DataTable();

        string[,] useMAQ;
        string[,] qtdMAQ;

        CLS_BDCONECTA Conn = new CLS_BDCONECTA();
        public Form1()
        {
            InitializeComponent();
            CriaGrid();
            AtualizaGrid();
            cbATU();

            dtPLAN.Text = DateTime.Now.AddDays(1).ToString();
        }

        #region BOTAO
        private void btSALVA_Click(object sender, EventArgs e)
        {
            string[,] Plano = new string[dataGridView1.Rows.Count, dataGridView1.Columns.Count];
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int l = 0; l < dataGridView1.ColumnCount; l++)
                {
                    if (dataGridView1.Rows[i].Cells[l].Value != null)
                    {
                        Plano[i, l] = dataGridView1.Rows[i].Cells[l].Value.ToString();
                    }
                }
            }

            if (txPLANO.Text == "")//INSERE
            {
                DialogResult YN = MessageBox.Show("Deseja lançar o plano ?", "Tem certeza?", MessageBoxButtons.YesNo);
                if (YN == DialogResult.Yes)
                {
                    string insert = "insert into prensa0130 values ('" + DateTime.Parse(dtPLAN.Text).ToString("yyyyMMdd") + "'," + cbOPE.Text + "," + lbTOTAL.Text.ToString().Replace(",", ".").Replace("%", "") + ")";
                    Conn.Play("", insert, "");

                    string[,] ID = Conn.FastSelect("select MAX(ID) from prensa0130");
                    insert = "";

                    for (int i = 0; i < Plano.GetLength(0); i++)
                    {
                        if (Plano[i, 0] != null)
                        {
                            string[,] prensa = Conn.FastSelect("select ID from prensa5030 where PRENSA='" + Plano[i, 4].ToUpper() + "'");
                            insert += "insert into prensa0131 values(" + ID[0, 0] + ",'" + Plano[i, 0] + "'," + Plano[i, 2] + "," + Plano[i, 5].ToString().Replace(",", ".") + ",'" + Plano[i, 3] + "'," + prensa[0, 0] + ") \n";
                        }
                    }
                    Conn.Play("", insert, "");
                    MessageBox.Show("Plano " + ID[0, 0] + " inserido!");
                    txPLANO.Text = ID[0, 0];
                }
            }
            else//UPDATE
            {
                DialogResult YN = MessageBox.Show("Deseja alterar o plano " + txPLANO.Text + " ?", "Tem certeza?", MessageBoxButtons.YesNo);
                if (YN == DialogResult.Yes)
                {
                    string upd = "update prensa0130 set data_prensa0130='" + DateTime.Parse(dtPLAN.Text).ToString("yyyyMMdd") + "',ope_prensa0130=" + cbOPE.Text + ",porcent_prensa0130=" + lbTOTAL.Text.ToString().Replace(",", ".").Replace("%","") + " where ID=" + txPLANO.Text;
                    string del = "delete from prensa0131 where ID=" + txPLANO.Text;
                    string insert = "";

                    for (int i = 0; i < Plano.GetLength(0); i++)
                    {
                        if (Plano[i, 0] != null)
                        {
                            string[,] prensa = Conn.FastSelect("select ID from prensa5030 where PRENSA='" + Plano[i, 4].ToUpper() + "'");
                            insert += "insert into prensa0131 values(" + txPLANO.Text + ",'" + Plano[i, 0] + "'," + Plano[i, 2] + "," + Plano[i, 5].ToString().Replace(",", ".") + ",'" + Plano[i, 3] + "'," + prensa[0, 0] + ") \n";
                        }
                    }
                    Conn.Play(upd, insert, del);

                    del = "";
                    string[,] altera_ope = Conn.FastSelect("select NUM_OF from prensa0132 where NUM_OF " +
                        "not in (select of_prensa0131 from prensa0131 where ID=" + txPLANO.Text + ") and ID=" + txPLANO.Text);
                    if (altera_ope[0, 0] != null)
                    {
                        for (int i = 0; i < altera_ope.GetLength(0); i++)
                        {
                            del += " delete from prensa0132 where ID="+txPLANO.Text+" and NUM_OF="+altera_ope[i,0];
                        }
                    }
                    Conn.Play("", "", del);

                    MessageBox.Show("Plano " + txPLANO.Text + " alterado!");
                }
            }
            btOPE.Enabled = true;
        }
        private void btOPE_Click(object sender, EventArgs e)
        {
            dataGridView1.Refresh();
            string[,] Plano = new string[dataGridView1.Rows.Count, dataGridView1.Columns.Count];
            string[,] maquinas = new string[useMAQ.GetLength(0), useMAQ.GetLength(1)];


            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int l = 0; l < dataGridView1.ColumnCount; l++)
                {
                    if (dataGridView1.Rows[i].Cells[l].Value != null)
                    {
                        Plano[i, l] = dataGridView1.Rows[i].Cells[l].Value.ToString();
                    }
                }
            }

            for (int i = 0; i < useMAQ.GetLength(0); i++)
            {
                if (useMAQ[i, 1] != "0" && useMAQ[i, 1] != null)
                {
                    maquinas[i, 0] = useMAQ[i, 0].ToUpper();
                    maquinas[i, 1] = useMAQ[i, 1];
                }
            }

            if (Plano[0, 0] != null)
            {
                string[,] idtext = Conn.FastSelect("select ID from prensa0130 where data_prensa0130 = '" + DateTime.Parse(dtPLAN.Text).ToString("yyyyMMdd") + "'");

                DialogResult YN = DialogResult.Yes;

                if (txPLANO.Text != "") { idtext[0, 0] = txPLANO.Text; }
                if (idtext[0, 0] != null && idtext[0, 0] != "")
                {
                    YN = MessageBox.Show("Deseja planejar OF's para os operadores? ", idtext[0, 0], MessageBoxButtons.YesNo);
                }

                if (YN == DialogResult.Yes)
                {
                    Ofs_Prensa abre = new Ofs_Prensa(Plano,txPLANO.Text,cbOPE.Text);
                    abre.Show();
                }
            }
            else
            {
                MessageBox.Show("Favor inserir OF's no plano");
            }
        }

        #endregion

        #region GRID
        public void CriaGrid()
        {
            Data.Columns.Add("OF", typeof(string));
            Data.Columns.Add("DESCRIÇÃO", typeof(string));
            Data.Columns.Add("QTD", typeof(string));
            Data.Columns.Add("TIPO", typeof(string));
            Data.Columns.Add("MAQUINA", typeof(string));
            Data.Columns.Add("TEMPO", typeof(string));
        }
        public void AtualizaGrid()
        {
            dataGridView1.DataSource = Data;

            dataGridView2.DataSource = Maq;

            dgwFAM.DataSource = Fam;
        }
        public void RemoveGrid()
        {
            for (int i = Data.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = Data.Rows[i];
                dr.Delete();
            }

            foreach (DataGridViewRow item in dataGridView1.SelectedRows)
            {
                dataGridView1.Rows.RemoveAt(item.Index);
            }
        }
        #endregion

        public void cbATU()
        {
            string[,] operador = Conn.FastSelect("select NOME from CADASTRO_FUNCIONARIO  where COD_CC=24 and ATIVO<>0 order by 1");
            for (int i = 1; i <= operador.GetLength(0); i++)
            {
                cbOPE.Items.Add(i);
            }
            cbOPE.SelectedIndex = 0;
        }
        public void PESQUISA()
        {
            double horas = 8;
            double HorasMAQ = 0;
            string[,] familias = Conn.FastSelect("select NOME,0 from PRENSA_FAMILIAS");
            string[,] quantidade = Conn.FastSelect("select NOME,0 from PRENSA_FAMILIAS");
            string[,] maquinas = Conn.FastSelect("select PRENSA,0 from prensa5030 where ATIVA=1");
            string[,] ordem = Conn.FastSelect("select * from prensa5031 order by 1,3");

            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                for (int z = 0; z < familias.GetLength(0); z++)
                {
                    if (dataGridView1.Rows[i].Cells[3].Value != null)
                    {
                        if (dataGridView1.Rows[i].Cells[3].Value.ToString() == familias[z, 0])
                        {
                            familias[z, 1] = (double.Parse(familias[z, 1]) + double.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString())).ToString();
                            quantidade[z, 1] = (int.Parse(quantidade[z, 1]) + int.Parse(dataGridView1.Rows[i].Cells[2].Value.ToString())).ToString();

                            for (int y = 0; y < ordem.GetLength(0); y++)
                            {
                                if (ordem[y, 0] == familias[z, 0] && dataGridView1.Rows[i].Cells[4].Value.ToString() == "")//JOGA NA PRENSA LIVRE
                                {
                                    string[,] verifica = Conn.FastSelect("select * from prensa5031 where familia_prensa5031='" + ordem[y, 0] + "' and maquina_prensa5031 in (select PRENSA from prensa5030 where ATIVA=1)");

                                    for (int v = 0; v < verifica.GetLength(0); v++)
                                    {
                                        for (int m = 0; m < maquinas.GetLength(0); m++)
                                        {
                                            if (maquinas[m, 0] == verifica[v, 1] && float.Parse(maquinas[m, 1]) <= horas)
                                            {
                                                if (dataGridView1.Rows[i].Cells[4].Value.ToString() == "")//JOGA PRENSA LIVRE DA FAMILIA
                                                {
                                                    maquinas[m, 1] = (double.Parse(maquinas[m, 1]) + double.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString())).ToString();
                                                    dataGridView1.Rows[i].Cells[4].Value = verifica[v, 1];
                                                }
                                            }
                                            else if (maquinas[m, 0] == verifica[v, 1] && float.Parse(maquinas[m, 1]) >= horas && verifica.GetLength(0) == v + 1)//JOGA PRENSA 1 SE TUDO ESTIVER CHEIO
                                            {
                                                for (int r = 0; r < maquinas.GetLength(0); r++)
                                                {
                                                    if (maquinas[r, 0] == verifica[0, 1])
                                                    {
                                                        if (dataGridView1.Rows[i].Cells[4].Value.ToString() == "")
                                                        {
                                                            maquinas[r, 1] = (double.Parse(maquinas[r, 1]) + double.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString())).ToString();
                                                            dataGridView1.Rows[i].Cells[4].Value = verifica[0, 1];
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    break;
                                }//JOGA NA PRENSA LIVRE
                                else if (ordem[y, 0] == familias[z, 0])//VERIFICA ALTERAÇÃO DE PRENSA E JOGA PARA A PRIMEIRA CASO INEXISTENTE
                                {
                                    string[,] verifica = Conn.FastSelect("select * from prensa5031 where familia_prensa5031='" + ordem[y, 0] + "' and maquina_prensa5031 in (select PRENSA from prensa5030 where ATIVA=1) " +
                                        "and maquina_prensa5031='" + dataGridView1.Rows[i].Cells[4].Value.ToString().ToUpper() + "'");

                                    if (verifica[0, 0] != null && verifica[0, 0] != "")
                                    {
                                        for (int m = 0; m < maquinas.GetLength(0); m++)
                                        {
                                            if (maquinas[m, 0] == dataGridView1.Rows[i].Cells[4].Value.ToString().ToUpper())
                                            {
                                                maquinas[m, 1] = (double.Parse(maquinas[m, 1]) + double.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString())).ToString();
                                            }
                                        }
                                        break;
                                    }
                                    else
                                    {
                                        MessageBox.Show("Prensa invalida para familia!");
                                        dataGridView1.Rows[i].Cells[4].Value = ordem[y, 1];

                                        for (int m = 0; m < maquinas.GetLength(0); m++)
                                        {
                                            if (maquinas[m, 0] == dataGridView1.Rows[i].Cells[4].Value.ToString().ToUpper())
                                            {
                                                maquinas[m, 1] = (double.Parse(maquinas[m, 1]) + double.Parse(dataGridView1.Rows[i].Cells[5].Value.ToString())).ToString();
                                            }
                                        }
                                    }
                                }//VERIFICA ALTERAÇÃO DE PRENSA E JOGA PARA A PRIMEIRA CASO INEXISTENTE
                            }
                        }
                    }
                }
            }//JOGA MAQUINA DA ORDEM E VERIFICA




            #region Colunas
            qtdMAQ = quantidade;
            Fam.Columns.Clear();
            for (int i = 0; i < quantidade.GetLength(0); i++)
            {
                if (quantidade[i, 1] != "0")
                {
                    Fam.Columns.Add(quantidade[i, 0], typeof(string));
                }
            }
            for (int i = 0; i < quantidade.GetLength(0); i++)
            {
                if (quantidade[i, 1] != "0")
                {
                    dgwFAM.Rows[0].Cells[Fam.Columns.IndexOf(quantidade[i, 0])].Value = quantidade[i, 1];
                }
            }

            useMAQ = maquinas;
            Maq.Columns.Clear();
            for (int i = 0; i < maquinas.GetLength(0); i++)
            {
                if (maquinas[i, 1] != "0")
                {
                    maquinas[i, 1] = ((float.Parse(maquinas[i, 1]) /*/ int.Parse(cbOPE.Text)*/)).ToString("0.00");
                    Maq.Columns.Add(maquinas[i, 0], typeof(string));
                }
            }
            for (int i = 0; i < maquinas.GetLength(0); i++)
            {
                if (maquinas[i, 1] != "0")
                {
                    dataGridView2.Rows[0].Cells[Maq.Columns.IndexOf(maquinas[i, 0])].Value = maquinas[i, 1];

                    HorasMAQ = HorasMAQ + float.Parse(maquinas[i, 1]);
                }
            }
            #endregion
            if (HorasMAQ != 0)
            {
                //lbTOTAL.Text = (((100 / horas) * HorasMAQ) / (dataGridView2.ColumnCount /** 2*/)).ToString("0.00") + "%";

                lbTOTAL.Text = (((100 / (horas * int.Parse(cbOPE.Text))) * HorasMAQ)).ToString("0.00") + "%";
            }
        }

        #region MAGIA
        private void txPLANO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txPLANO.Text != "")
                {
                    string[,] chama = Conn.FastSelect("select of_prensa0131,descr_prd_pr5030,qtde_prensa0131,familia_prensa0131,PRENSA,temp_prensa0131,data_prensa0130,ope_prensa0130 from prensa0130 " +
                        "left join prensa0131 on prensa0131.ID = prensa0130.ID " +
                        "left join prensa5030 on prensa5030.ID = maq_prensa0131 " +
                        "left join PCP_Capa_OF on NUM_OF = of_prensa0131 " +
                        "left join pr5030 on cod_prd_pr5030 = COD_PROD " +
                        "where prensa0130.ID = " + txPLANO.Text + " order by familia_prensa0131");

                    if (chama[0, 0] != null)
                    {
                        RemoveGrid();
                        for (int i = 0; i < chama.GetLength(0); i++)
                        {
                            Data.Rows.Add(chama[i, 0], chama[i, 1], chama[i, 2], chama[i, 3], chama[i, 4], chama[i, 5]);
                            dtPLAN.Text = chama[0, 6];
                            cbOPE.Text = chama[0, 7];
                        }
                        if (DateTime.Parse(dtPLAN.Text) < DateTime.Today)
                        {
                            btOPE.Enabled = false;
                            btSALVA.Enabled = false;
                        }
                        else
                        {
                            btOPE.Enabled = true;
                            btSALVA.Enabled = true;
                        }
                    }
                    PESQUISA();
                }
            }
            else
            {
                RemoveGrid();
                AtualizaGrid();
            }
        }
        private void dtPLAN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                string[,] idtext = Conn.FastSelect("select ID,ope_prensa0130 from prensa0130 where data_prensa0130 = '" + DateTime.Parse(dtPLAN.Text).ToString("yyyyMMdd") + "'");

                if (DateTime.Parse(dtPLAN.Text) < DateTime.Today)
                {
                    if (idtext[0, 0] != null)
                    {
                        txPLANO.Text = idtext[0, 0];
                        cbOPE.Text = idtext[0, 1];
                    }

                    KeyPressEventArgs press = new KeyPressEventArgs((char)Keys.Enter);
                    txPLANO_KeyPress(this, press);

                    btOPE.Enabled = false;
                    MessageBox.Show("Impossivel planejar o passado");
                }
                else
                {
                    if (idtext[0, 0] != null)
                    {
                        txPLANO.Text = idtext[0, 0];
                        cbOPE.Text = idtext[0, 1];
                    }

                    KeyPressEventArgs press = new KeyPressEventArgs((char)Keys.Enter);
                    txPLANO_KeyPress(this, press);

                    btOPE.Enabled = true;
                    btSALVA.Enabled = true;
                }
            }
        }
        private void dtPLAN_Leave(object sender, EventArgs e)
        {
            string[,] idtext = Conn.FastSelect("select ID,ope_prensa0130 from prensa0130 where data_prensa0130 = '" + DateTime.Parse(dtPLAN.Text).ToString("yyyyMMdd") + "'");

            if (DateTime.Parse(dtPLAN.Text) < DateTime.Today)
            {
                if (idtext[0, 0] != null)
                {
                    txPLANO.Text = idtext[0, 0];
                    cbOPE.Text = idtext[0, 1];
                }

                KeyPressEventArgs press = new KeyPressEventArgs((char)Keys.Enter);
                txPLANO_KeyPress(this, press);

                btOPE.Enabled = false;
                btSALVA.Enabled = false;
                MessageBox.Show("Impossivel planejar o passado");
            }
            else
            {
                if (idtext[0, 0] != null)
                {
                    txPLANO.Text = idtext[0, 0];
                    cbOPE.Text = idtext[0, 1];
                }

                btOPE.Enabled = true;
                btSALVA.Enabled = true;
            }
        }
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {          

            if (dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[0].Value != null)
            {
                string[,] confere = Conn.FastSelect("select of_prensa0131,data_prensa0130 from prensa0131 " +
                    "left join prensa0130 on prensa0130.ID=prensa0131.ID " +
                    "where of_prensa0131=" + dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[0].Value);

                DialogResult YN=DialogResult.Yes;
                if (confere[0, 0] != null)
                {
                    YN = MessageBox.Show("OF "+ confere[0,0] + " ja foi planejada anteriormente "+ confere[0, 1] + ", gostaria de lança-la novamente?", "Tem certeza?", MessageBoxButtons.YesNo);
                }

                if (YN == DialogResult.Yes)
                {
                    string existe = "M";
                    for (int i = 0; i < dataGridView1.RowCount; i++)
                    {
                        if (dataGridView1.Rows[i].Cells[4].Value != null
                            && dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[0].Value.ToString() == dataGridView1.Rows[i].Cells[0].Value.ToString()
                            && dataGridView1.SelectedCells[0].RowIndex != i)
                        {
                            existe = "S";
                        }
                    }

                    if (existe != "S")
                    {
                        string[,] verifica = Conn.FastSelect("select NUM_OF from PCP_Capa_OF where NUM_OF=" + dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[0].Value.ToString() + " and STATUS_OF in ('E') and SETOR=2");

                        if (verifica[0, 0] != null && verifica[0, 0] != "")
                        {
                            string[,] select = Conn.FastSelect("select descr_prd_pr5030,convert(int,QTDE_OF/rendimento_et9030) QTD,familia,TEMPO*convert(int,QTDE_OF/rendimento_et9030) temp  from PCP_Capa_OF " +
                            "left join pr5030 on cod_prd_pr5030 = COD_PROD " +
                            "left join PRENSA_PRODUTOS on PRENSA_PRODUTOS.COD_PROD = PCP_Capa_OF.COD_PROD " +
                            "LEFT JOIN ET9030 ON PCP_CAPA_OF.COD_PROD = cod_prod_et9030 " +
                            "left join PRENSA_FAMILIAS on NOME=FAMILIA " +
                            "where NUM_OF =" + dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[0].Value.ToString());

                            if (select[0, 0] != null)
                            {
                                dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[1].Value = select[0, 0];
                                dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[2].Value = select[0, 1];
                                dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[3].Value = select[0, 2];
                                dataGridView1.Rows[dataGridView1.SelectedCells[0].RowIndex].Cells[5].Value = select[0, 3];
                            }

                            AtualizaGrid();
                            PESQUISA();
                        }
                        else
                        {
                            MessageBox.Show("Somente OF's da prensa em andameto!");

                            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedCells[0].RowIndex);
                        }
                    }
                    else
                    {
                        MessageBox.Show("OF ja se encontra no plano!");

                        dataGridView1.Rows.RemoveAt(dataGridView1.SelectedCells[0].RowIndex);

                        AtualizaGrid();
                        PESQUISA();
                    }
                }
                else
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.SelectedCells[0].RowIndex);
                }
            }
        }
        private void dataGridView1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Back)
            {
                Data.Rows.RemoveAt(dataGridView1.SelectedCells[0].RowIndex);
                PESQUISA();
            }
        }
        private void cbOPE_SelectedIndexChanged(object sender, EventArgs e)
        {
            PESQUISA();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult YN = MessageBox.Show("Tem certeza que deseja fechar?", "Aviso!", MessageBoxButtons.YesNo);

            if (YN == DialogResult.No)
            {
                e.Cancel = true;
            }
        }


        #endregion

        
    }
}
