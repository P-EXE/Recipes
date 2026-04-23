using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Models;

public class CategoryModel {
	public CategoryModel() { }
	public CategoryModel(string name, ImageSource imageSource) {
		Name = name;
		ImageSource = imageSource;
	}
	public string Name { get; set; }
	public ImageSource ImageSource { get; set; }
}