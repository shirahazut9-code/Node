using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> lst = CreateList();
            Print(lst);
            Console.WriteLine("----------------");
            Node<int> R_lst = Reverse();
            Print(R_lst);

        }
          public static Node<int> CreateList()
        {
            Node<int> first = new Node<int>(8);
            Node<int> last = first;
            for (int i = 0; i < 3; i++)
            {
                last.SetNext(new Node<int>(i));
                last = last.GetNext();
            }
            return first;
        }
        public static void Print(Node<int> lst)
        {
            while (lst != null)
            {
                Console.WriteLine(lst);
                lst = lst.GetNext();
            }
        }
        public static Node<int> Reverse()
        {
            Node<int> lst = null;
            for (int i = 0; i < 4; i++)
            {
                lst = new Node<int>(i, lst);
            }
            return lst;
        }
        public static  Node<int> ArrLst(int[]arr)
        {
            Node<int> first = new Node<int>(arr[0]);
            Node<int> last = first;
            for(int i=1; i<arr.Length; i++)
            {
                last.SetNext(new Node<int>(arr[i]));
                last = last.GetNext();
            }
            return first;

        }
        public static int Avg(Node<int>lst)
        {
            int Count = 0;
            int Sum  = 0;
            while(lst != null)
            {
                Count++;
                Sum=Sum+lst.GetValue();
                lst = lst.GetNext();
            }
            return Sum/Count;
        }
        public static int LstMax(Node<int>lst)
        {
            int Max=lst.GetValue();
            while(lst != null)
            {
                if(lst.GetValue()>Max)
                {
                    Max = lst.GetValue();
                }
                lst=lst.GetNext();
            }
            return Max;
        }
        public static int LstMin(Node<int> lst)
        {
            int min = lst.GetValue();
            while (lst != null)
            {
                if (lst.GetValue() < min)
                {
                    min = lst.GetValue();
                    
                }
               lst= lst.GetNext();
            }
            return min;

        }
        public static bool DigitInLst(Node<int>lst ,int num )
        {
            while(lst != null)
            {
                if( lst.GetValue() == num)
                {
                    return true;
                }
                lst=lst.GetNext();
            }
            return false;

        }
        public static Node<int> firstDig( Node<int>lst,int num)
        {
            while (lst != null)
            {
                if ((lst.GetValue() == num))
                {
                    return lst;

                }
                lst = lst.GetNext();
            }
            return null;    
        }


        
    }

}

