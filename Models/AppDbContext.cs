using CRM.Api.Seed; // Import for seeding data
using CRM.Shared; // Import shared CRM models
using CRM.Shared.Campaign; // Import shared CRM campaign models
using CRM.Shared.Customers; // Import shared CRM customer models
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // Import ASP.NET Core Identity Entity Framework Core
using Microsoft.EntityFrameworkCore; // Import Entity Framework Core
using Microsoft.EntityFrameworkCore.Metadata.Internal; // Import EF Core metadata
using System; // Import System namespace
using System.Collections.Generic; // Import System collections
using System.Linq; // Import LINQ functionalities
using System.Threading.Tasks; // Import Task-based asynchronous programming
using Action = CRM.Shared.Action; // Alias for Action model

namespace CRM.API.Models
{
    /// <summary>
    /// Represents the application's database context.
    /// </summary>
    public class AppDbContext : IdentityDbContext<CRMUser>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppDbContext"/> class.
        /// </summary>
        /// <param name="options">The options for this context.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            // Constructor
        }

        // DbSet properties representing database tables

        // CRM Priority Code
        public DbSet<PriorityCode> PriorityCode { get; set; }

        // CRM Case Origin Code
        public DbSet<CaseOriginCode> CaseOriginCode { get; set; }

        // CRM Case Type Code
        public DbSet<CaseTypeCode> CaseTypeCode { get; set; }

        // CRM Products
        public DbSet<CRM.Shared.product> products { get; set; }

        // CRM Type Code
        public DbSet<CRM.Shared.TypeCode> TypeCode { get; set; }

        // CRM Industry Code
        public DbSet<IndustryCode> IndustryCode { get; set; }

        // CRM Campaign Status Code
        public DbSet<CampaignStatusCode> CampaignStatusCode { get; set; }

        // CRM Ownership Code
        public DbSet<OwnershipCode> OwnershipCode { get; set; }

        // CRM State Code
        public DbSet<StateCode> StateCode { get; set; }

        // CRM Accounts
        public DbSet<Account> Accounts { get; set; }

        // CRM Contacts
        public DbSet<Contact> Contacts { get; set; }

        // CRM Addresses
        public DbSet<Address> Address { get; set; }

        // CRM Emails
        public DbSet<Email> Email { get; set; }

        // CRM Phones
        public DbSet<Phone> Phone { get; set; }

        // CRM Social
        public DbSet<Social> Social { get; set; }

        // CRM Social Type
        public DbSet<SocialType> SocialType { get; set; }

        // CRM Chats
        public DbSet<Chat> Chats { get; set; }

        // CRM Actions
        public DbSet<Action> Action { get; set; }

        // CRM Cases
        public DbSet<Case> Case { get; set; }

        #region LookUp tables

        // CRM Phone Type
        public DbSet<PhoneType> PhoneType { get; set; }

        // CRM Phone Network
        public DbSet<PhoneNetwork> PhoneNetwork { get; set; }

        // CRM Email Type
        public DbSet<EmailType> EmailType { get; set; }

        // CRM Social Channel
        public DbSet<SocialChannel> SocialChannel { get; set; }

        // CRM Address Type Code
        public DbSet<AddressTypeCode> AddressTypeCode { get; set; }

        // CRM Preferred Appointment Day Code
        public DbSet<PreferredAppointmentDayCode> PreferredAppointmentDayCode { get; set; }

        // CRM Preferred Appointment Time Code
        public DbSet<PreferredAppointmentTimeCode> PreferredAppointmentTimeCode { get; set; }

        // CRM Shipping Method Code
        public DbSet<ShippingMethodCode> ShippingMethodCode { get; set; }

        // CRM Family Status Codes
        public DbSet<FamilyStatusCode> FamilyStatusCodes { get; set; }

        // CRM Gender Code
        public DbSet<GenderCode> GenderCode { get; set; }

        // CRM Preferred Contact Method Code
        public DbSet<PreferredContactMethodCode> PreferredContactMethodCode { get; set; }

        // CRM Education Code
        public DbSet<EducationCode> EducationCode { get; set; }

        #endregion

        // Additional CRM tables

        // CRM Account-Account Relationship
        public DbSet<AccountAccount> AccountAccount { get; set; }

        // CRM Contact-Contact Relationship
        public DbSet<ContactContact> ContactContact { get; set; }

        // CRM Account-Contact Relationship
        public DbSet<AccountContact> AccountContact { get; set; }

        // CRM Contact Role Code
        public DbSet<ContactRoleCode> ContactRoleCode { get; set; }

        // CRM Account Role Code
        public DbSet<AccountRoleCode> AccountRoleCode { get; set; }

        // CRM Account-Contact-Role Code
        public DbSet<AccountContactRoleCode> AccountContactRoleCode { get; set; }

        // CRM Response Campaign
        public DbSet<ResponseCampaign> ResponseCampaign { get; set; }

        // CRM Response
        public DbSet<Response> Response { get; set; }

        // CRM Campaigns
        public DbSet<Campaigns> Campaigns { get; set; }

        // CRM Phone Call
        public DbSet<PhoneCall> PhoneCall { get; set; } 

        // CRM Customer Type Code
        public DbSet<CustomerTypeCode> CustomerTypeCode { get; set; } 

        /// <summary>
        /// Customize the model when it is being created.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Call base implementation
            base.OnModelCreating(modelBuilder);

            // Seed data using extension method
            modelBuilder.Seed();
        }
    }
}
