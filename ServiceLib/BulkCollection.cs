using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLib
{   public class BulkCollection<T> : IEnumerable<T>, ICloneable
    {
        private const int ChunkSize = 1000000000;
        private readonly T[][] _chunks;
        public long Count { get; }
        public BulkCollection(long count)
        {
            Count = count;
            long numberOfChunks = count / ChunkSize;
            long lastChunkSize = count % ChunkSize;
            _chunks = new T[numberOfChunks + (lastChunkSize > 0  ? 1 :0)][];
            for (long i = 0; i < numberOfChunks; i++)
            {
                _chunks[i] = new T[ChunkSize];
            }
            if (lastChunkSize > 0)
            {
                _chunks[^1] = new T[lastChunkSize];
            }                
        }
        public BulkCollection(BulkCollection<T> bulkcollection)
        {     
            
        }
        public T this[long index]
        {
            get
            {
                if (index < 0 || index >= Count)
                {
                    throw new IndexOutOfRangeException();
                }
                long chunkIndex = index/ChunkSize;
                int itemIndexInChunk = (int)(index % ChunkSize);
                return _chunks[chunkIndex][itemIndexInChunk];
            }
            set
            {
                if (index < 0 || index >= Count)
                {
                    throw new IndexOutOfRangeException();
                }
                long chunkIndex = index / ChunkSize;
                int itemIndexInChunk = (int)(index % ChunkSize);
                _chunks[chunkIndex][itemIndexInChunk] = value;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new BulkEnumerator<T>(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }

    public class BulkEnumerator<T> : IEnumerator<T>
    {
        private long _index = -1;
        BulkCollection<T> bulkCollection;
        private T currentValue;
        private bool disposedValue;

        public T Current => currentValue;

        object IEnumerator.Current => Current;

        public BulkEnumerator(BulkCollection<T> bulkCollection)
        {
            this.bulkCollection = bulkCollection;
            _index = -1;
            currentValue = default(T);
        }
        public bool MoveNext()
        {
            //Avoids going beyond the end of the collection.
            if (++_index >= bulkCollection.Count)
            {
                return false;
            }
            else
            {
                // Set current box to next item in collection.
                currentValue = bulkCollection[_index];
            }
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~BulkEnumerator()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
