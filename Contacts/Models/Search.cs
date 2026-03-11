using System;
namespace Contacts.Models {
    public class Search {
        public string SearchTerm { get; set; }

        public Search() {}

        public Search(string searchTerm) {
            SearchTerm = searchTerm;
        }
    }
}

