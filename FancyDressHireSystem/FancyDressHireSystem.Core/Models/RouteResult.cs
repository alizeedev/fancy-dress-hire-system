namespace FancyDressHireSystem.Core.Models
{
    ///<summary>
    ///The shortest route from the counter to a costume's rack.
    ///</summary>
    public class RouteResult
    {
        ///<summary>Creates a route result.</summary>
        public RouteResult(string location, string[] path, int metres)
        {
            Location = location;
            Path = path;
            Metres = metres;
        }

        ///<summary>The rack's name, e.g. "Masquerade Rack B"</summary>
        public string Location { get; }

        ///<summary>Every place on the walk, from the counter to the rack</summary>
        public string[] Path { get; }

        ///<summary>Total walking distance in metres</summary>
        public int Metres { get; }
    }
}