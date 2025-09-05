import React, { Component } from 'react';

export class Home extends Component {
    constructor(props) {
        super(props);
        this.handleSubmit = this.handleSubmit.bind(this);
    }

    handleSubmit(e) {
        alert('The value is: ' + this.input.value);
        e.preventDefault();
    }

    render() {
        return (
            <form onSubmit={this.handleSubmit}>
                <label>
                    Name:
          <input type="text" ref={(input) => this.input = input} />
                </label>
                <input type="submit" value="Submit" />
            </form>
        );
    }
  /*constructor(props) {
        super(props);
        this.state = {
            FirstName=" ",
            LastName='',
            MobileNo='',
            Email='',
            DateOfBirth='',
            Qualification='',
            City=''
        }
        this.FirstName = this.FirstName.bind(this);
        this.LastName = this.LastName.bind(this);
        this.MobileNo = this.MobileNo.bind(this);
        this.Email = this.Email.bind(this);
        this.DateOfBirth = this.DateOfBirth.bind(this);
        this.Qualification = this.Qualification.bind(this);
        this.City = this.City.bind(this);
    }

    FirstName(event) {
        this.setState({ FirstName: event.target.value })
    }
    LastName(event) {
        this.setState({ LastName: event.target.value })
    }
    MobileNo(event) {
        this.setState({ MobileNo: event.target.value })
    }
    DateOfBirth(event) {
        this.setState({ DateOfBirth: event.target.value })
    }
    Qualification(event) {
        this.setState({ Qualification: event.target.value })
    }
    City(event) {
        this.setState({ City: event.target.value })
    }
   
  render () {
    return (
        <div>
            <form >
                <h2>Registration Details</h2>
                <tr>
                    <td> <label>FirstName :</label></td>
                    <td> <input type='text' value={this.state.FirstName} onChange={this.state.FirstName} placeholder="Enter Last name"  /></td>
                </tr>
                <tr>
                    <td> <label>LastName :</label></td>
                    <td> <input type='text' value={this.state.LastName} onChange={this.state.LastName} placeholder="Enter Last name" /></td>
                </tr>
                <tr>
                    <td> <label>Mobile No :</label></td>
                    <td> <input type='text' value={this.state.MobileNo} onChange={this.state.MobileNo} placeholder="Enter Mobile No" /></td>
                </tr>
                <tr>
                    <td> <label>Email :</label></td>
                    <td> <input type='text' value={this.state.Email} onChange={this.state.Email} placeholder="Enter Email" /></td>
                </tr>
                <tr>
                    <td> <label>DateOfBirth:</label></td>
                    <td> <input type='text' value={this.state.DateOfBirth} onChange={this.state.DateOfBirth} placeholder="Enter DOB" /></td>
                </tr>
                <tr>
                    <td> <label>Qualification :</label></td>
                    <td> <input type='text' value={this.state.Qualification} onChange={this.state.Qualification} placeholder="Enter Qualification" /></td>
                </tr>
                <tr>
                    <td> <label>City :</label></td>
                    <td> <input type='text' value={this.state.City} onChange={this.state.City} placeholder="Enter City Name" /></td>
                </tr>
                <Button type="submit">Create Account</Button>
            </form>
      </div> 
    );
  }*/
   
}

export default Home