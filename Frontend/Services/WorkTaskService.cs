namespace Frontend.Services
{
    public class WorkTaskService
    {
        /* GetStatusText():
         * Oversætter arbejdsopgavens status til dansk.
         * Ændrer ikke den oprindelige værdi i databasen.
         */
        public string GetStatusText(string status)
        {
            switch(status)
            {
                case "Unassigned":
                    return "Kladde";

                case "Assigned":
                    return "Planlagt";

                case "InProgress":
                    return "Igangværende";

                case "Completed":
                    return "Afsluttet";

                default:
                    return "Ikke defineret";
            }
        }
    }
}
