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
    public partial class Horarios : Form
    {
        CLS_BDCONECTA Conn = new CLS_BDCONECTA();

        Ofs_Prensa chama ;
        public Horarios(Ofs_Prensa antes)
        {
            InitializeComponent();

            chama = antes;

            cbHORA.Items.Add("0 - MANHA");
            cbHORA.Items.Add("1 - TARDE");
            cbHORA.Items.Add("2 - NOITE");

            string[,] operador = Conn.FastSelect("select NOME from CADASTRO_FUNCIONARIO  where COD_CC=24 and ATIVO<>0 order by 1");
            for (int i = 0; i < operador.GetLength(0); i++)
            {
                cbOPE1.Items.Add(operador[i, 0].ToUpper());
            }
        }

        private void btSALVAR_Click(object sender, EventArgs e)
        {
            string[,] cod = Conn.FastSelect("select CODIGO from CADASTRO_FUNCIONARIO  where NOME='" + cbOPE1.Text + "'");
            string upd = "update prensa5032 set horario=" + cbHORA.Text.Split('-')[0] + " where operador='"+cod[0,0]+"'";

            Conn.Play(upd, "", "");

            chama.Calcula();
        }
        private void cbOPE1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[,] operador = Conn.FastSelect("select horario  " +
                "from CADASTRO_FUNCIONARIO  " +
                "left join prensa5032 on CODIGO = operador " +
                "where COD_CC = 24 and ATIVO <> 0 " +
                "and NOME='"+cbOPE1.Text+"'" +
                "group by codigo, nome, horario order by 1 ");

            cbHORA.SelectedIndex = int.Parse(operador[0, 0]);
        }
    }
}
