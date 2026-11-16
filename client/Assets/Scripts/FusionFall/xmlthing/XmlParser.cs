using System.Collections;
using System.Xml;

namespace xmlthing
{
	internal class XmlParser
	{
		private string fileName;

		private Stack m_names;

		private XmlTextReader reader;

		public event OnElementStartD OnElementStart;

		public event OnElementEndD OnElementEnd;

		public event OnElementDataD OnElementData;

		public XmlParser()
		{
			reader = null;
			fileName = "";
			m_names = new Stack();
		}

		public int Load(string filename)
		{
			fileName = filename;
			reader = new XmlTextReader(fileName);
			if (reader == null)
			{
				return 0;
			}
			return 1;
		}

		public int Parse()
		{
			if (reader == null)
			{
				return 0;
			}
			while (reader.Read())
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
				{
					m_names.Push(reader.Name);
					attr[] array = new attr[reader.AttributeCount];
					if (reader.HasAttributes)
					{
						for (int i = 0; i < reader.AttributeCount; i++)
						{
							reader.MoveToAttribute(i);
							attr attr2 = new attr
							{
								attrName = reader.Name,
								attrVal = reader.Value
							};
							array[i] = attr2;
						}
					}
					if (OnElementStart != null)
					{
						OnElementStart(reader.Name, reader.NamespaceURI, reader.AttributeCount, array);
					}
					break;
				}
				case XmlNodeType.EndElement:
					m_names.Pop();
					if (OnElementEnd != null)
					{
						OnElementEnd(reader.Name);
					}
					break;
				case XmlNodeType.Text:
				{
					string name = (string)m_names.Peek();
					if (OnElementData != null)
					{
						OnElementData(name, reader.Value);
					}
					break;
				}
				}
			}
			return 1;
		}
	}
}
