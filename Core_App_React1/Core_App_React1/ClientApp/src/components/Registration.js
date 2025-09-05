import React, { Component } from 'react';
export class Registration extends Component {

    constructor() {
        super();
        this.state = {           
            Name='',
            Email='',
            Password='',
            City='',
            Department=''
        }
                this.Name = this.Name.bind(this),
                this.Email = this.Email.bind(this),
                this.Password = this.Password.bind(this),
                this.Email = this.Email.bind(this),
            this.Password = this.Password.bind(this)
    }

    Name(event) {
        this.setState({ Name: event.target.value})
    }
    render() {
        return (
            <div>
                <label>Enter User Name</label>
                <Input type="text" onChange={this.EmployeeName} placeholder="Enter Employee Name" />
            </div>

        )
    }
}

export default Registration

