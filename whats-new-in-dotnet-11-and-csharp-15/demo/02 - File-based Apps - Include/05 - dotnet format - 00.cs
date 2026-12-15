using System.Text;

var fellowship=new List<string>{"Frodo","Sam" ,  "Gandalf","Aragorn"};

foreach(var member   in fellowship){
        if(member=="Gandalf"){Console.WriteLine( "You shall not pass!" );}
  else
  Console.WriteLine( member );
}
