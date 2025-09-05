import React, { Component } from 'react';
import { Route } from 'react-router';
import { Layout } from './components/Layout';
import './custom.css'
import Reg from './components/Reg';
import Login from './components/Login';

export default class App extends Component {
  static displayName = App.name;

  render () {
    return (
      <Layout>
       
      
            <Route path='/reg' component={Reg} />
            <Route path='/login' component={Login} />
      </Layout>
    );
  }
}
