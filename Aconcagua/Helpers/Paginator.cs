using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Aconcagua.Helpers {
    public class Paginator<T> {

        public enum PaginatorPolicy {
            Paginate, Append
        }

        public PaginatorPolicy Policy { get; set; }

        public int Page { get; private set; } = 1;
        public int Size { get; private set; } = 5;

        public int TotalPages { get; private set; } = 0;
        public int TotalElements { get; private set;  } = 0;

        public bool HasNext => Page < TotalPages;
        public bool HasPrevious => Page > 1;

        private Func<int, int, Task<Page<T>>> _loader; 

        public ObservableCollection<T> Items { get; } = new ObservableCollection<T>();


        public Paginator() { }



        public void Add(IEnumerable<T> items) {
            if (Policy == PaginatorPolicy.Paginate) Items.Clear();
            foreach(var item in items) {
                Items.Add(item);
            }
        }

        public void Clear() {
            Items.Clear();
        }

        public Paginator<T> Loader(Func<int, int, Task<Page<T>>> loader) {
            _loader = loader;
            return this;
        }

        public async Task<Paginator<T>> Load() {
            return await Go(Page);
        }

        public async Task<Paginator<T>> Go(int page) {

            if (_loader == null)
                return this;

            if (page < 1)
                return this;

            if (TotalPages > 0 && page > TotalPages)
                return this;
            var data = await this._loader
                .Invoke(page -1, Size);
            Add(data.Content);
            this.Page = data.Pageable.Number + 1;
            this.TotalPages = data.Pageable.TotalPages;
            this.TotalElements = data.Pageable.TotalElements;
            return this;
        }


        public async Task<Paginator<T>> Next() {
            if (!HasNext) return this;
            return await Go(Page + 1);
        }

        public async Task<Paginator<T>> Previous() {
            if (!HasPrevious) return this;
            return await Go(Page - 1);
        }

        public async Task<Paginator<T>> First() {
            return await Go(1);
        }

        public async Task<Paginator<T>> Last() {
            return await Go(TotalPages);
        }




    }
}
