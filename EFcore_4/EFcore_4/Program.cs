using EFcore_4.Airline_Models;
using EFcore_4.DB_Contexts;
using Microsoft.EntityFrameworkCore;

namespace EFcore_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var dbcontext = new AirlinDBContext();

            #region Section A
            //Q1

            var egyptAirAircraftsAndRoutes = dbcontext.Airlines
            .Where(a => a.Name == "EgyptAir")
            .Include(a => a.Aircrafts)
                .ThenInclude(ac => ac.Aircraft_Routes)
                    .ThenInclude(ar => ar.Route)
            .ToList();

            //Q2
            var AirlineEmployees = dbcontext.Airlines.Include(
                airline => airline.Employees!
            ).ThenInclude(emp => emp.Emp_Qualifications).ToList();


            //Q3
            var AirlineTransactions = dbcontext.Airlines
                .Include(a => a.Transactions)   
                .ToList();

            //Q4
            var AircraftRoutesModel = dbcontext.Routes
                .Include(r => r.Aircraft_Routes)          
                    .ThenInclude(ar => ar.Aircraft)      
                .ToList();

            //Q5
            var aircraftAirlinesPhones = dbcontext.Aircrafts
                .Include(ac => ac.Airline)                    
                    .ThenInclude(al => al.Phones)     
                .ToList();
            #endregion
            #region Section B
            //Q1
            var allEmpAirlines = dbcontext.Employees
                .GroupJoin(
                    dbcontext.Airlines,
                    emp => emp.AL_Id,
                    al => al.Id,
                    (emp, al) => new
                    {
                        EmployeeName = emp.Name,
                        AirlineNames = al
                    }
                ).SelectMany(
                    empAl => empAl.AirlineNames.DefaultIfEmpty(),
                    (empAl, al) => new
                    {
                        empAl.EmployeeName,
                        AirlineName = al != null ? al.Name : "No Airline"
                    }
                )
                .ToList();
            //Q2
            var routesAircraftModelAirline = dbcontext.Routes.GroupJoin(
                dbcontext.Aircraft_Routes,
                r => r.Id,
                ar => ar.Route_Id,
                (r, ar) => new
                {
                    Route = r,
                    AircraftRoutes = ar
                }).SelectMany(group => group.AircraftRoutes.DefaultIfEmpty(),(group, ar) => new
                {
                    group.Route,
                    Aircraft_Route = ar 
                }).GroupJoin(
                    dbcontext.Aircrafts,
                    temp => temp.Aircraft_Route != null ? temp.Aircraft_Route.AC_Id : 0,
                    ac => ac.Id,
                    (temp, ac) => new
                    {
                        temp.Route,
                        Aircrafts = ac
                    }).SelectMany(group => group.Aircrafts.DefaultIfEmpty(),(group, ac) => new
                    {
                        group.Route,
                        Aircraft = ac != null ? ac : null
                    }).GroupJoin(
                        dbcontext.Airlines,
                        temp => temp.Aircraft != null ? temp.Aircraft.AL_Id : 0,
                        al => al.Id,
                        (temp, al) => new
                        {
                            temp.Route,
                            temp.Aircraft,
                            Airlines = al
                        }).SelectMany(group => group.Airlines.DefaultIfEmpty(),(group, al) => new
                        {
                            group.Route,
                            group.Aircraft,
                            Airline = al != null ? al : null
                        }).ToList();
            //Q3
            var AirlineAircrafts = dbcontext.Airlines.GroupJoin(
                dbcontext.Aircrafts,
                al => al.Id,
                ac => ac.AL_Id,
                (al, ac) => new
                {
                    Airline = al,
                    Aircrafts = ac
                }).SelectMany(group => group.Aircrafts.DefaultIfEmpty(),(group, ac) => new
                {
                    group.Airline,
                    Aircraft = ac != null ? ac.Model : "Unknown Model"
                }).ToList();

            //Q4
            var TransactionsAirlines = dbcontext.Transactions.Where(t => t.Amount > 20000).GroupJoin(
                dbcontext.Airlines,
                tr => tr.AL_Id,
                al => al.Id,
                (tr, al) => new
                {
                    Transaction = tr,
                    Airlines = al
                }).SelectMany(group => group.Airlines.DefaultIfEmpty(),(group, al) => new
                {
                    group.Transaction,
                    AirlineName = al != null ? al.Name : "No Airline"
                }).ToList();
            #endregion
        }
    }
}
