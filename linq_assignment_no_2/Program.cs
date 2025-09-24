



public class Program
{

    public static void Main(string[] args)
    {
        // lets solve the linq assignment no 2 

        // lets import the both the files 

        string biscuitFilePath = "C:\\Users\\Varad Dhumale\\Desktop\\data\\6_linq_assignment\\linq_assignment_no_2\\linq_assignment_no_2\\biscuits.txt";
        string orderFilePath = "C:\\Users\\Varad Dhumale\\Desktop\\data\\6_linq_assignment\\linq_assignment_no_2\\linq_assignment_no_2\\order.txt";

        // check file exist or not 
        if(!File.Exists(biscuitFilePath) && !File.Exists(orderFilePath))
        {
            Console.WriteLine("files you are looking for is not exists");
            return;
        }

        var biscuits = File.ReadAllLines(biscuitFilePath)
                              .Select(line =>
                              {
                                  var parts = line.Split('|'); // lines are splitting on the |
                                  //foreach (var x in parts)
                                  //{
                                  //    Console.WriteLine(x.Trim());
                                  //}
                                  //Console.WriteLine("--");
                                  return new
                                  { // after splitting returning the new type as 
                                      Id = int.Parse(parts[0].Trim()),
                                      Name = parts[1].Trim().Trim('"')
                                  };
                              }).ToList();


        // lets make the order data in required format 
        var orders = File.ReadAllLines(orderFilePath)
                            .Select(line =>
                            {
                                var parts = line.Split('|');
                                return new
                                {
                                    Id = int.Parse(parts[0].Trim()),
                                    Boxes = int.Parse(parts[1].Trim())
                                };
                            }).ToList();

        // now in order there are some duplicate entries 
        // so we need to sum this 

        var finalOrder = orders.GroupBy(x => new { x.Id }) // first grouping on ID
                               .Select(y => new
                               {
                                   // and sending new type as id and sum of boxex
                                   Id = y.Key.Id,
                                   totalBox = y.Sum(s => s.Boxes)
                               });


        // lets make the final solution 

        var finalSolution = from b in biscuits
                                         join o in finalOrder
                                         on b.Id equals o.Id into joined // joined will save the table of joined 
                                         from order in joined.DefaultIfEmpty()// default value if no value in columns 
                                         select new
                                         {
                                             b.Name,
                                             Boxes = order?.totalBox  ?? 0 // if no total boxex then 0 
                                         };

        foreach (var x in finalSolution)
        {
            Console.WriteLine(x);
        }




    }
}