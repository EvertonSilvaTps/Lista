using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista
{
    public class ListaContato
    {
        public Contato Head { get; set; }
        public Contato Tail { get; set; }
        public int Contador { get; set; }


        public ListaContato()
        {
            Head = null;
            Tail = null;
            Contador = 0;
        }

        public bool Vazia()
        {
            if (this.Head == null)
                return true;
            else
                return false;
        }

        public void InsereInicio(Contato c)   //            <<<  Estilo Pilha  >>>
        {
            if (Vazia())
            {
                this.Head = c;
                this.Tail = c;
            }
            else
            {
                c.Proximo = this.Head;   // o proximo do objeto que vai vir recebe o antigo head
                this.Head = c;  // o head passa a ser o contato que veio
            }

        }

                                // Ex >  1                  3             2
        public void InsereMeio(Contato anterior, Contato proximo, Contato novo)
        {
            anterior.Proximo = novo;  // depois do menor valor entra o objeto
            novo.Proximo = proximo;   // depois do novo objeto entra o proximo

        }


        public void InsereFim(Contato c)     //     <<<  Estilo fila  >>>
        {
            this.Tail.Proximo = c;  // Proximo recebe o contato
            this.Tail = c;  // agora o fim passa a ser o contato
        }


        public void InserirContato(Contato c)
        {
            if (Vazia())
            {
                InsereInicio(c);
            }
            else
            {
                if (string.Compare(c.Nome, this.Head.Nome, StringComparison.Ordinal) < 0)
                    InsereInicio(c);
                else if((string.Compare(c.Nome, this.Tail.Nome, StringComparison.Ordinal) > 0))
                {
                    InsereFim(c);
                }
                else
                {
                    Contato proximo = this.Head.Proximo;
                    Contato anterior = null;
                    while (String.Compare(c.Nome, proximo.Nome, StringComparison.Ordinal) > 0)
                    {
                        anterior = proximo;
                        proximo = proximo.Proximo;   // objeto proximo que era o head = recebe o proximo dele
                    }
                    InsereMeio(anterior, proximo, c);


                }
            }

        }
        public void RemoveInicio()
        {

        }


        public void RemoveMeio()
        {

        }


        public void RemoveFim()
        {

        }

        public void ImprimeLista()
        {

        }

        public int Tamanho()
        {
            return Contador;
        }


    }
}
