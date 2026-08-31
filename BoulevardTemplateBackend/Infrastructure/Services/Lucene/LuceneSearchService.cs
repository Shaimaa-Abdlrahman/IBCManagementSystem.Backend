using System;
using System.Collections.Generic;
using System.IO;
using Application.Common.Interfaces.Services.Lucene;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.QueryParsers;
using Lucene.Net.QueryParsers.Classic;
using Lucene.Net.Search;
using Lucene.Net.Store;
using Lucene.Net.Util;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace Infrastructure.Services.Lucene
{
    public class LuceneSearchService<T> : ISearchService<T> where T : class
    {
        private readonly string _indexPath;
        private readonly FSDirectory _directory;
        private readonly IndexWriterConfig config;

        public LuceneSearchService()
        {
            _indexPath = Path.Combine(System.IO.Directory.GetCurrentDirectory(), "lucene_index");
            _directory = FSDirectory.Open(new DirectoryInfo(_indexPath));
            config = new IndexWriterConfig(LuceneVersion.LUCENE_48, new StandardAnalyzer(LuceneVersion.LUCENE_48));
        }


        public void Index(T entity)
        {
            var doc = new Document();
            using var writer = new IndexWriter(_directory, config);
            foreach (var prop in typeof(T).GetProperties())
            {
                var value = prop.GetValue(entity);
                if (value != null)
                {
                    string stringValue = value.ToString().Replace("-", "").Replace("_", "").ToLower(); // Normalize to lowercase

                    if (prop.PropertyType == typeof(string))
                    {
                        doc.Add(new TextField(prop.Name, stringValue, Field.Store.YES)); // Use TextField
                    }
                    else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(double) || prop.PropertyType == typeof(float))
                    {
                        doc.Add(new StringField(prop.Name, stringValue, Field.Store.YES));
                    }
                    else if (prop.PropertyType == typeof(Guid))
                    {
                        doc.Add(new StringField(prop.Name, value.ToString(), Field.Store.YES));
                    }
                    else if (prop.PropertyType == typeof(DateTime))
                    {
                        doc.Add(new StringField(prop.Name, ((DateTime)value).ToString("yyyyMMddHHmmss"), Field.Store.YES));
                    }
                    else if (prop.PropertyType == typeof(DateTimeOffset))
                    {
                        doc.Add(new StringField(prop.Name, ((DateTimeOffset)value).ToString("yyyyMMddHHmmss"), Field.Store.YES));
                    }
                }
            }

            writer.UpdateDocument(new Term("Id", typeof(T).GetProperty("Id")?.GetValue(entity)?.ToString()), doc);
            writer.Commit();
        }

        public void Delete(string id)
        {
            using var writer = new IndexWriter(_directory, config);
            writer.DeleteDocuments(new Term("Id", id));
            writer.Commit();
        }

        //public List<T> Search(string query, int limit = 10)
        //{
        //    using var reader = DirectoryReader.Open(_directory);
        //    var searcher = new IndexSearcher(reader);
        //    var parser = new MultiFieldQueryParser(LuceneVersion.LUCENE_48, typeof(T).GetProperties().Select(p => p.Name).ToArray(), new StandardAnalyzer(LuceneVersion.LUCENE_48));
        //    var luceneQuery = parser.Parse(query);
        //    var hits = searcher.Search(luceneQuery, limit).ScoreDocs;

        //    var results = new List<T>();
        //    foreach (var hit in hits)
        //    {
        //        var foundDoc = searcher.Doc(hit.Doc);
        //        var instance = Activator.CreateInstance<T>();

        //        foreach (var prop in typeof(T).GetProperties())
        //        {
        //            var fieldValue = foundDoc.Get(prop.Name);
        //            if (fieldValue != null && prop.CanWrite)
        //            {
        //                object convertedValue = fieldValue;
        //                if (prop.PropertyType == typeof(int))
        //                {
        //                    convertedValue = int.Parse(fieldValue);
        //                }
        //                else if (prop.PropertyType == typeof(double))
        //                {
        //                    convertedValue = double.Parse(fieldValue);
        //                }
        //                else if (prop.PropertyType == typeof(DateTime))
        //                {
        //                    convertedValue = DateTime.ParseExact(fieldValue, "yyyyMMddHHmmss", null);
        //                }

        //                prop.SetValue(instance, Convert.ChangeType(convertedValue, prop.PropertyType));
        //            }
        //        }

        //        results.Add(instance);
        //    }
        //    return results;
        //}

        public List<T> Search(string query, int limit = 10)
        {
            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);

            // Convert query to lowercase
            query = query.Replace("-", "").Replace("_", "").ToLower();

            // Create wildcard queries for each property
            var booleanQuery = new BooleanQuery();
            foreach (var prop in typeof(T).GetProperties())
            {
                var wildcardQuery = new WildcardQuery(new Term(prop.Name, $"*{query}*"));
                booleanQuery.Add(wildcardQuery, Occur.SHOULD);
            }

            var hits = searcher.Search(booleanQuery, limit).ScoreDocs;

            var results = new List<T>();
            foreach (var hit in hits)
            {
                var foundDoc = searcher.Doc(hit.Doc);
                var instance = Activator.CreateInstance<T>();

                foreach (var prop in typeof(T).GetProperties())
                {
                    var fieldValue = foundDoc.Get(prop.Name);
                    if (fieldValue != null && prop.CanWrite)
                    {
                        object convertedValue = fieldValue;
                        if (prop.PropertyType == typeof(int))
                        {
                            convertedValue = int.Parse(fieldValue);
                        }
                        else if (prop.PropertyType == typeof(double))
                        {
                            convertedValue = double.Parse(fieldValue);
                        }
                        else if (prop.PropertyType == typeof(DateTime))
                        {
                            convertedValue = DateTime.ParseExact(fieldValue, "yyyyMMddHHmmss", null);
                        }
                        else if (prop.PropertyType == typeof(Guid))
                        {
                            if (Guid.TryParse(fieldValue, out var guidValue))
                            {
                                convertedValue = guidValue;
                            }
                            else
                            {
                                throw new InvalidCastException($"Invalid cast from '{fieldValue}' to 'System.Guid'.");
                            }
                        }


                        prop.SetValue(instance, Convert.ChangeType(convertedValue, prop.PropertyType));
                    }
                }

                results.Add(instance);
            }
            return results;
        }

        public List<T> Search(IEnumerable<string> queries, int limit = 10)
        {
            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);

            // Convert query to lowercase
            var lowerCaseQueries = queries.Select(q => q.Replace("-", "").Replace("_", "").ToLower()).ToList();

            // Create wildcard queries for each property
            var booleanQuery = new BooleanQuery();
            var results = new List<T>();
            foreach (var query in lowerCaseQueries)
            {
                foreach (var prop in typeof(T).GetProperties())
                {
                    var wildcardQuery = new WildcardQuery(new Term(prop.Name, $"*{query}*"));
                    booleanQuery.Add(wildcardQuery, Occur.SHOULD); // Add wildcard query for each term
                }

                var hits = searcher.Search(booleanQuery, limit).ScoreDocs;


                foreach (var hit in hits)
                {
                    var foundDoc = searcher.Doc(hit.Doc);
                    var instance = Activator.CreateInstance<T>();

                    foreach (var prop in typeof(T).GetProperties())
                    {
                        var fieldValue = foundDoc.Get(prop.Name);
                        if (fieldValue != null && prop.CanWrite)
                        {
                            object convertedValue = fieldValue;
                            if (prop.PropertyType == typeof(int))
                            {
                                convertedValue = int.Parse(fieldValue);
                            }
                            else if (prop.PropertyType == typeof(double))
                            {
                                convertedValue = double.Parse(fieldValue);
                            }
                            else if (prop.PropertyType == typeof(DateTime))
                            {
                                convertedValue = DateTime.ParseExact(fieldValue, "yyyyMMddHHmmss", null);
                            }
                            else if (prop.PropertyType == typeof(DateTimeOffset))
                            {
                                convertedValue = DateTimeOffset.ParseExact(fieldValue, "yyyyMMddHHmmss", null);
                            }
                            else if (prop.PropertyType == typeof(Guid))
                            {
                                if (Guid.TryParse(fieldValue, out var guidValue))
                                {
                                    convertedValue = guidValue;
                                }
                                else
                                {
                                    throw new InvalidCastException($"Invalid cast from '{fieldValue}' to 'System.Guid'.");
                                }
                            }


                            prop.SetValue(instance, Convert.ChangeType(convertedValue, prop.PropertyType));
                        }
                    }

                    results.Add(instance);
                }
            }
            return results;
        }



    }
}
