using MvcTraining.Entities;
using MvcTraining.Models;

namespace MvcTraining.Mappings
{
    public static class CompanyMappings
    {
        public static Company ToCompany(this CreateCompanyModel model)
        {
            var company = new Company();
            model.ApplyTo(company);
            return company;
        }

        public static void ApplyTo(this CreateCompanyModel model, Company company)
        {
            company.Name = model.Name;
            CopyAddress(model.Address, company.Address);
        }

        public static void ApplyTo(this EditCompanyModel model, Company company)
        {
            company.Name = model.Name;
            CopyAddress(model.Address, company.Address);
            CopyContact(model.Contact, company.Contact);
        }

        public static EditCompanyModel ToEditCompanyModel(this Company company)
        {
            var model = new EditCompanyModel { Name = company.Name };
            CopyAddress(company.Address, model.Address);
            CopyContact(company.Contact, model.Contact);
            return model;
        }

        private static void CopyAddress(Address source, Address target)
        {
            target.Street = source.Street;
            target.ZipCode = source.ZipCode;
            target.City = source.City;
            target.Country = source.Country;
        }

        private static void CopyContact(Contact source, Contact target)
        {
            target.Phone = source.Phone;
            target.EMail = source.EMail;
            target.Homepage = source.Homepage;
        }
    }

    public static class PersonMappings
    {
        public static Person ToPerson(this CreatePersonModel model)
        {
            var person = new Person();
            model.ApplyTo(person);
            return person;
        }

        public static void ApplyTo(this CreatePersonModel model, Person person)
        {
            person.Gender = model.Gender;
            person.GivenName = model.GivenName;
            person.LastName = model.LastName;
        }

        public static EditPersonModel ToEditPersonModel(this Person person)
        {
            return new EditPersonModel
            {
                Gender = person.Gender,
                GivenName = person.GivenName,
                LastName = person.LastName,
                AddressZipCode = person.Address.ZipCode,
                AddressCity = person.Address.City,
                AddressStreet = person.Address.Street,
                AddressCountry = person.Address.Country
            };
        }
    }
}
